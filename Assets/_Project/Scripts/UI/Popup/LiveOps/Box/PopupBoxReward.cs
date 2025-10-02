using System.Collections.Generic;
using DG.Tweening;
using RabbitDog.UIManagements;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WholeMart.UI
{
    public abstract class PopupBoxReward : UILayer
    {
        [SerializeField] private Image dim;
        [SerializeField] private RectTransform root;
        [SerializeField] private Animator levelBoxAnimator;
        [SerializeField] private List<CellItemViewCommon> rewardViews;
        
        protected abstract AssetType AssetType { get; }

        private bool isTouchable = true;
        private List<RewardData> rewards = new();

        protected override void OnPreEnter(object param)
        {
            base.OnPreEnter(param);
            levelBoxAnimator.Play("Open_Ready", 0, 0);
            isTouchable = true;
        }
        
        public void OnClickClaim()
        {
            if (!isTouchable)
                return;
            isTouchable = false;
            var assetData = UserDataManager.Instance.GetAssetData();
            var step = assetData.GetAssetExtraHigh(AssetType);
            var spec = SpecDataManager.Instance.GetSpecBoxByBoxStep(AssetType, step);
            assetData.SetExtraHigh(AssetType, (short)spec.next_step);
            assetData.UseAsset(AssetType, spec.need_asset_value);
            rewards.Clear();
            for (var i = 0; i < spec.RewardGroups.Count; i++)
            {
                var reward = spec.RewardGroups[i];
                assetData.AddReward(reward);
                rewards.Add(new RewardData(reward, reward.RewardAmount));
            }

            var rewardCount = rewards.Count;
            for (var i = 0; i < rewardViews.Count; i++)
            {
                if (i < rewardCount)
                {
                    rewardViews[i].gameObject.SetActive(true);
                    rewardViews[i].SetData(rewards[i], null);
                    SoundManager.PlaySFX("sfx_ingame_ticket_get");
                }
                else
                {
                    rewardViews[i].gameObject.SetActive(false);
                }
            }
            
            levelBoxAnimator.Play($"Open_StarChest_{rewardCount}");
            SoundManager.PlaySFX("sfx_rewards");
        }
        
        public async void OnClickClose()
        {
            dim.DOFade(0, 0.25f);
            var data = new PopupItemRewardEffect.PopupItemRewardEffectParam();
            for (var i = 0; i < rewards.Count; i++)
            {
                data.AddReward(rewards[i], rewardViews[i].transform.position);
            }
            var popup = await SceneUILayerManager.Instance.PushUILayerAsync<PopupItemRewardEffect>(data);
            CloseThisUILayer();
        }

        protected override void OnBackButton(ref bool offPrevUI) { }
    }
}