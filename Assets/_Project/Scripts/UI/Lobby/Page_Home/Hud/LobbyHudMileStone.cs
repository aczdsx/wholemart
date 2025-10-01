using System;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using TMPro;
using UnityEngine;
using WholeMart;
using WholeMart.Common;

namespace WholeMart.UI
{
    public class LobbyHudMileStone : LobbyHudBase
    {
        [SerializeField] private TMP_Text txtTime;
        [SerializeField] private BMSlider sliderGauge;
        [SerializeField] private CellItemViewCommon cellReward;
        [SerializeField] private SimpleSwapper ticket;
        [SerializeField] private GameObject goActive;
        [SerializeField] private GameObject goLock;
        [SerializeField] private TMP_Text txtLock;

        private bool _isRewarding = false;
        private RewardBundle _rewardBundle;

        private void Awake()
        {
            RefreshUI();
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
                return;
            }
            
            goActive.SetActive(true);
            goLock.SetActive(false);
            
            var milestoneData = UserDataManager.Instance.GetMileStoneData();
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

                if (!_isRewarding)
                {
                }
            }

            ticket.Swap(SimpleSwapType.Custom_0 + milestoneData.Season - 1);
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
    }
}