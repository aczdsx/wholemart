// using System.Collections.Generic;
// using System.Linq;
// using Cysharp.Text;
// using Cysharp.Threading.Tasks;
// using PP008.gRPC.Hive;
// using TMPro;
// using UnityEngine;
// using WholeMart.Common;
// using WholeMart.UI;
//
// public class PopupLevelBoxReward : PopupBase
// {
//     [SerializeField] private Animator levelBoxAnimator;
//     [SerializeField] private List<CellItemViewBase> rewardViews;
//     [SerializeField] private List<CellItemViewBase> adRewardViews;
//     [SerializeField] private GameObject[] btnClaimWithAd;
//     [SerializeField] private GameObject btnClaimDefault;
//     [SerializeField] private TMP_Text txtAdRemainCount;
//
//     private bool isTouchable = true;
//     private List<RewardData> rewards = new();
//
//     public override void Show()
//     {
//         base.Show();
//         levelBoxAnimator.Play("Open_Ready", 0, 0);
//         var canShowAd = Facade.Spec.GetOption(eOption.LOCK_AD_LEVELBOX) <= Facade.stage && PeriodicHelper.IsPermitted(ePeriodicId.AdLevelBox);
//         var adRemainCount = PeriodicHelper.GetRemainCount(ePeriodicId.AdLevelBox);
//         var dailyCount = PeriodicHelper.GetDailyCount(ePeriodicId.AdLevelBox);
//         foreach (var btn in btnClaimWithAd) btn.SetActive(canShowAd);
//         btnClaimDefault.SetActive(!canShowAd);
//         txtAdRemainCount.SetTextFormat("{0}/{1}", adRemainCount, dailyCount);
//         isTouchable = true;
//     }
//
//     public void OnClickClaim()
//     {
//         if (!isTouchable)
//             return;
//         isTouchable = false;
//         int levelBoxStep = PDManager.Data.Info.LevelBoxStep;
//         var levelBoxSpec = Facade.Spec.LevelBox.All.First(x => !x.is_ad && x.box_step == levelBoxStep);
//         PDManager.Data.Info.SetLevelBoxStep(levelBoxSpec.next_step);
//         PDManager.Data.Info.AddLevelBoxCount(-levelBoxSpec.need_asset_value);
//         var serverShop = Facade.Spec.ServerShop.Get(levelBoxSpec.ItemId);
//         GrpcManager.Instance.Shop.PurchaseAsync(serverShop, "LevelBoxReward", "LevelBoxReward").Forget();
//         NextStep(false, serverShop);
//     }
//
//     public void OnClickClaimWithAd()
//     {
//         if (!isTouchable)
//             return;
//         isTouchable = false;
//         AdNetworkManager.Inst.ShowRewardAd("LevelBoxReward", success =>
//         {
//             if (!success)
//             {
//                 isTouchable = true;
//                 return;
//             }
//
//             PeriodicHelper.AddCount(ePeriodicId.AdLevelBox);
//             int levelBoxStep = PDManager.Data.Info.LevelBoxStep;
//             LogManager.AD_REWARD("RewardedAd", "LevelBoxReward", $"ad_level_box_{levelBoxStep}", "1");
//             var levelBoxSpec = Facade.Spec.LevelBox.All.First(x => x.is_ad && x.box_step == levelBoxStep);
//             PDManager.Data.Info.SetLevelBoxStep(levelBoxSpec.next_step);
//             PDManager.Data.Info.AddLevelBoxCount(-levelBoxSpec.need_asset_value);
//             var serverShop = Facade.Spec.ServerShop.Get(levelBoxSpec.ItemId);
//             GrpcManager.Instance.Shop.PurchaseAsync(serverShop, "LevelBoxReward_WithAds", "LevelBoxReward_WithAds").Forget();
//             NextStep(true, serverShop);
//         });
//     }
//
//     private void NextStep(bool isAd, ServerShop serverShop)
//     {
//         var hud = LobbyUI.Inst.Hud.GetHud<UIHudLevelBox>();
//         hud.UpdateHud();
//         PDManager.SaveImmediately();
//         rewards.Clear();
//         foreach (ServerShopReward reward in serverShop.RewardsToData)
//         {
//             if (null == reward)
//             {
//                 continue;
//             }
//             if (reward.ItemIdToData.MainType == eItemMainType.BUNDLE)
//             {
//                 var bundles = Facade.Spec.ItemBundle.GetByBundleId(reward.ItemIdToData.ItemId);
//                 foreach (var bundle in bundles)
//                 {
//                     rewards.Add(new (Facade.Spec.ServerItem.Get(bundle.ItemId), (uint) bundle.ItemCount));
//                 }
//                 continue;
//             }
//
//             rewards.Add(new (Facade.Spec.ServerItem.Get(reward.ItemId), (uint) reward.ItemCount));
//         }
//         var rewardCount = rewards.Count;
//
//         var rewardViews = isAd ? adRewardViews : this.rewardViews;
//         for (var i = 0; i < rewardViews.Count; i++)
//         {
//             if (i < rewardCount)
//             {
//                 rewardViews[i].gameObject.SetActive(true);
//                 rewardViews[i].SetData(rewards[i], null);
//                 SoundManager.PlaySFX("sfx_ingame_ticket_get");
//             }
//             else
//             {
//                 rewardViews[i].gameObject.SetActive(false);
//             }
//         }
//
//         var animKey = isAd ? $"Open_StarChest_{rewardCount}_AD" : $"Open_StarChest_{rewardCount}";
//         levelBoxAnimator.Play(animKey);
//         SoundManager.PlaySFX("sfx_rewards");
//     }
//
//     public void OnClickClose()
//     {
//         Hide();
//
//         var rewardBundle = new RewardBundle(true);
//
//         foreach (var reward in rewards)
//         {
//             rewardBundle.Add((eItem) reward.Spec.ItemId, reward.Amount);
//         }
//
//         UICurrencyView.Lock();
//         ItemSystem.ShowLobbyDropReward(rewardBundle).Forget();
//     }
// }
