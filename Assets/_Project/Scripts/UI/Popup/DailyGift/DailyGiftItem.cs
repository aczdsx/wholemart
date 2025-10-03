
using CookApps.Inspector;
using DG.Tweening;
using RabbitDog.UIManagements;
using UnityEngine;
using WholeMart.Common;

namespace WholeMart.UI
{
    public class DailyGiftItem : MonoBehaviour
    {
        /// 획득 가능한 날짜 인덱스
        [SerializeField, Range(0, 6)] private int _dayIndex;
        /// 획득 가능한경우
        [SerializeField, Required] private GameObject _goActivated;
        /// 이미 획득 했음
        [SerializeField, Required] private GameObject _goDone;
        /// 기본
        [SerializeField, Required] private GameObject _goDefault;
        /// 선물 아이템
        [SerializeField, Required] private CellItemViewCommon _gift;

        [SerializeField, Required] private Animator _animator;
        [SerializeField, Required] private GameObject _goRewardEffect;
        [SerializeField, Required] private DailyGiftItem _nextItem;
        
        
        
        private SpecRewardGroup _earnedReward;

        private void Awake()
        {
            _goRewardEffect.SetActive(false);
            _animator.enabled = false;
        }

        private void Start()
        {
            SetRewardItem();
            CheckAttendanceReward();
        }

        private void SetRewardItem()
        {
            SpecDailyGift spec = null;
            
            for (var i = 0; i < SpecDataManager.Instance.SpecDailyGift.All.Count; i++)
            {
                if (SpecDataManager.Instance.SpecDailyGift.All[i].day_count == _dayIndex)
                {
                    spec = SpecDataManager.Instance.SpecDailyGift.All[i];
                    break;
                }
            }
            if (spec == null)
               return;

            _earnedReward = spec.RewardGroups[0];
            _gift.SetData(new RewardData(_earnedReward, _earnedReward.RewardAmount), null);
        }
        
        private void CheckAttendanceReward()
        {
            var userData = UserDataManager.Instance.GetAssetData();
            var earnedDays = userData.GetAssetAmount(AssetType.Attendance);
            var nextReceiveTime = userData.GetAssetExtra(AssetType.Attendance);
            var days = earnedDays % 7;
            var canReceive = nextReceiveTime < TimeSystem.Instance.CurrentTimeUtc10.ToIntTimestamp();
            // 7일 주기
            if (days == _dayIndex && canReceive)
            {
                SetCanReceiveAttendanceReward();
            }
            else if (days > _dayIndex)
            {
                SetAlreadyReceivedAttendanceReward();
            }
            else if(days == 0 && _dayIndex == 6 && !canReceive) // 7일차 받은 경우
            {
                SetAlreadyReceivedAttendanceReward();
            }
            else
            {
                SetNotYet();
            }
        }

        /// <summary>
        /// 획득 가능한 상태
        /// </summary>
        private void SetCanReceiveAttendanceReward()
        {
            _goDefault.SetActive(false);
            _goActivated.SetActive(true);
            _goDone.SetActive(false);
        }
        
        /// <summary>
        /// 이미 획득한 상태
        /// </summary>
        private void SetAlreadyReceivedAttendanceReward()
        {
            _goDefault.SetActive(false);
            _goActivated.SetActive(false);
            _goDone.SetActive(true);
        }

        /// <summary>
        /// 획득 가능하지 않음
        /// </summary>
        private void SetNotYet()
        {
            _goDefault.SetActive(true);
            _goActivated.SetActive(false);
            _goDone.SetActive(false);
        }

        // 수령 버튼 클릭
        public void OnClickClaim()
        {
            if(_earnedReward == null)
                return;
            
            var userData = UserDataManager.Instance.GetAssetData();
            var nextReceiveTime = userData.GetAssetExtra(AssetType.Attendance);
            var canReceive = nextReceiveTime < TimeSystem.Instance.CurrentTimeUtc10.ToIntTimestamp();
            if (!canReceive)
                return;

            _animator.enabled = true;
            userData.AddReward(_earnedReward);
            if (_earnedReward.RewardType == RewardType.Asset && (AssetType)_earnedReward.RewardId == AssetType.Coin)
            {
                userData.DecreaseExtra(AssetType.Coin, (int)_earnedReward.RewardAmount);
            }
            userData.AddAsset(AssetType.Attendance, 1);
            userData.SetExtra(AssetType.Attendance, TimeSystem.Instance.NextDayUtc10.ToIntTimestamp());
        }

        public void OnAnimationOpen()
        {
            SoundManager.PlaySFX("sfx_rewards");
            
            // 애니메이션
            _gift.transform.DOScale(1f, 0.25f).SetEase(Ease.OutBack).From(0.5f);
            
            CheckAttendanceReward();
            _goRewardEffect.SetActive(true);
            if(_nextItem)
                _nextItem.AnimationIdle();
            
            // 팝업 닫기 버튼 노출
            var popup = SceneUILayerManager.Instance.GetUILayer<PopupDailyGift>();
            if (popup)
            {
                popup.ShowCloseButton();
            }
        }

        public void AnimationIdle()
        {
            _animator.Play("DailyBonusItem_Idle");
            _animator.speed = 1;
        }
    }
}