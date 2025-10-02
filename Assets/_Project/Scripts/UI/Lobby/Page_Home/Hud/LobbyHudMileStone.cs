using System;
using System.Threading;
using DG.Tweening;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using TMPro;
using UnityEngine;
using WholeMart.Common;

namespace WholeMart.UI
{
    public class LobbyHudMileStone : LobbyHudBase
    {
        [SerializeField] private TMP_Text txtTime;
        [SerializeField] private BMSlider sliderGauge;
        [SerializeField] private CellItemViewCommon cellReward;
        [SerializeField] private SimpleSwapper[] tickets;
        [SerializeField] private GameObject goActive;
        [SerializeField] private GameObject goLock;
        [SerializeField] private TMP_Text txtLock;
        [SerializeField] private BMButton button;
        [SerializeField] private DOTweenAnimation rewardAnim;
        [SerializeField] private CellItemViewCommon cellRewardAnim;
        [SerializeField] private UIFlyToTargetCurved flyAnim;

        private bool _isRewarding = false;
        private RewardBundle _rewardBundle;
        private UserMileStoneDataContainer _mileStoneData;
        private CancellationTokenSource _sequenceCts;
        private LobbyMain _lobbyMain;

        private void Awake()
        {
            _mileStoneData = UserDataManager.Instance.GetMileStoneData();
            RefreshUI();
            rewardAnim.gameObject.SetActive(false);
            flyAnim.gameObject.SetActive(false);
        }

        private void RefreshUI()
        {
            var stageId = UserDataManager.Instance.GetStageData().NextStage;
            var isLocked = SpecOptionDict.MileStoneUnlockStage > stageId;
            if (isLocked)
            {
                goActive.SetActive(false);
                goLock.SetActive(true);
                txtLock.text = "Unlock_Level".Localize(SpecOptionDict.MileStoneUnlockStage);
                button.interactable = false;
                return;
            }
            goActive.SetActive(true);
            goLock.SetActive(false);
            button.interactable = true;

            _mileStoneData ??= UserDataManager.Instance.GetMileStoneData();
            var milestoneData = _mileStoneData;
            if (milestoneData == null)
                return;

            var currLevel = milestoneData.CurrentLevel;
            var maxLevel = milestoneData.MaxLevel;
            bool isMaxLevel = currLevel >= maxLevel;

            if (isMaxLevel)
            {
                sliderGauge.SetValue(1, 1, "Finished".Localize());
                cellReward.gameObject.SetActive(false);
            }
            else
            {
                var currentMileStone = milestoneData.CurrentMileStone;
                sliderGauge.SetValue(milestoneData.TrimmedPoint, milestoneData.NeedPoint);
                cellReward.gameObject.SetActive(true);
                var reward = currentMileStone.Spec.RewardGroups[0];
                cellReward.SetData(new RewardData(reward, reward.RewardAmount), null);
            }

            tickets.Swap(SimpleSwapType.Custom_0 + milestoneData.Season - 1);
        }

        private float elapsedTime = 0f;
        private void Update()
        {
            elapsedTime += Time.deltaTime;
            if (elapsedTime >= 0.33333f)
            {
                UpdateTimer();
                elapsedTime = 0f;
            }
        }
        
        private void UpdateTimer()
        {
            var mileStoneData = UserDataManager.Instance.GetMileStoneData();
            txtTime.text = (mileStoneData.EndTimestamp - ServerTime.GetServerTime().ToIntTimestamp()).ToLeftTimeStringCommon();
        }

        public void OnClick()
        {
            SceneUILayerManager.Instance.PushUILayerAsync<PopupMileStone>().Forget();
        }

        public override bool IsNeedToShowEnterFlow()
        {
            return _mileStoneData.UnclaimedPoint > 0;
        }
        
        public override void PrepareEnterFlow(LobbyMain lobbyMain)
        {
            if (_mileStoneData.UnclaimedPoint <= 0)
                return;

            _lobbyMain = lobbyMain;
            if (_mileStoneData.UnclaimedPoint >= _mileStoneData.NeedPoint - _mileStoneData.TrimmedPoint)
            {
                lobbyMain.AddTouchBlockRef();
            }
        }
        
        public override async Awaitable ShowEnterFlow(CancellationToken token)
        {
            await PlayUnclaimedSequenceAsync(token);
        }

        public async Awaitable PlayUnclaimedSequenceAsync(CancellationToken token = default)
        {
            try
            {
                if (_isRewarding)
                    return;

                _mileStoneData ??= UserDataManager.Instance.GetMileStoneData();
                if (_mileStoneData == null)
                    return;

                if (_mileStoneData.UnclaimedPoint <= 0)
                    return;
                
                flyAnim.gameObject.SetActive(true);
                flyAnim.Launch();
                
                while (flyAnim.IsFlying)
                {
                    await Awaitable.NextFrameAsync(token);
                }

                _rewardBundle ??= new RewardBundle();
                _rewardBundle.rewards.Clear();

                _isRewarding = true;
                ResetSequenceToken();
                using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(token, _sequenceCts.Token);

                while (_mileStoneData.UnclaimedPoint > 0 && !linkedCts.IsCancellationRequested)
                {
                    var currentMileStone = _mileStoneData.CurrentMileStone;
                    if (currentMileStone == null)
                    {
                        _mileStoneData.SubtractUnclaimedPoint(_mileStoneData.UnclaimedPoint);
                        break;
                    }

                    var needPoint = _mileStoneData.NeedPoint;
                    if (needPoint <= 0)
                    {
                        if (!_mileStoneData.TryClaimCurrentMileStone(_rewardBundle))
                            break;

                        ShowRewardAnim(_rewardBundle.rewards[0]);
                        _rewardBundle.rewards.Clear();
                        RefreshUI();
                        await Awaitable.NextFrameAsync(linkedCts.Token);
                        continue;
                    }

                    var trimmedPoint = _mileStoneData.TrimmedPoint;
                    var remainToFill = Mathf.Max(needPoint - trimmedPoint, 0);
                    if (remainToFill <= 0)
                    {
                        if (!_mileStoneData.TryClaimCurrentMileStone(_rewardBundle))
                            break;
                        ShowRewardAnim(_rewardBundle.rewards[0]);
                        _rewardBundle.rewards.Clear();
                        RefreshUI();
                        await Awaitable.NextFrameAsync(linkedCts.Token);
                        continue;
                    }

                    var consume = Math.Min(remainToFill, _mileStoneData.UnclaimedPoint);
                    if (consume <= 0)
                        break;

                    var startValue = trimmedPoint;
                    var targetValue = Mathf.Min(needPoint, trimmedPoint + consume);

                    _mileStoneData.SubtractUnclaimedPoint(consume);

                    await AnimateGaugeAsync(startValue, targetValue, needPoint, linkedCts.Token);

                    if (Mathf.Approximately(targetValue, needPoint))
                    {
                        if (_mileStoneData.TryClaimCurrentMileStone(_rewardBundle))
                        {
                            ShowRewardAnim(_rewardBundle.rewards[0]);
                            _rewardBundle.rewards.Clear();
                        }
                        RefreshUI();
                        await Awaitable.NextFrameAsync(linkedCts.Token);
                    }
                }
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                _isRewarding = false;
                _lobbyMain?.ReleaseTouchBlockRef();
                RefreshUI();
                ClearSequenceToken();
            }
        }

        private void ShowRewardAnim(RewardData reward)
        {
            cellRewardAnim.SetData(reward, null);
            rewardAnim.gameObject.SetActive(true);
            if (reward.Reward.RewardType == RewardType.Asset && reward.Reward.RewardId == (int)AssetType.Coin)
            {
                UserDataManager.Instance.GetAssetData().DecreaseExtra(AssetType.Coin, (int)reward.Amount);
            }
        }

        private void ResetSequenceToken()
        {
            ClearSequenceToken();
            _sequenceCts = new CancellationTokenSource();
        }

        private void ClearSequenceToken()
        {
            if (_sequenceCts == null)
                return;

            _sequenceCts.Cancel();
            _sequenceCts.Dispose();
            _sequenceCts = null;
        }

        private async Awaitable AnimateGaugeAsync(float from, float to, float max, CancellationToken token)
        {
            if (max <= 0f)
            {
                sliderGauge.SetValue(0f, 1f);
                return;
            }

            if (Mathf.Approximately(from, to))
            {
                sliderGauge.SetValue(to, max);
                return;
            }

            var duration = Mathf.Abs(to / max - from / max);
            var elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                var t = Mathf.Clamp01(elapsed / duration);
                var current = Mathf.Lerp(from, to, t);
                sliderGauge.SetValue(current, max);
                await Awaitable.NextFrameAsync(token);
            }

            sliderGauge.SetValue(to, max);
        }
    }
}
