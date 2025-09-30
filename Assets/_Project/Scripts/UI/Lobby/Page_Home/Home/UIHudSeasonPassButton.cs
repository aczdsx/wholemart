// using TMPro;
// using UnityEngine;
// using UnityEngine.UI;
// using System.Collections;
// using WholeMart;
// using WholeMart.UI;
//
// public class LobbyHudSeasonPassButton : LobbyHudBase
// {
//     [SerializeField] private GameObject goButton;
//     [SerializeField] private GameObject goRedDot;
//     [SerializeField] private GameObject goDone;
//     [SerializeField] private TMP_Text txtRedDot;
//     [SerializeField] private TMP_Text txtTime;
//     [SerializeField] private GameObject goTimer;
//     [SerializeField] private GameObject goActive;
//     [SerializeField] private GameObject goLock;
//     [SerializeField] private TMP_Text txtLock;
//     [SerializeField] private Image imgGauge;
//     [SerializeField] private GameObject idleParticle;
//     [SerializeField] private GameObject rewardParticle;
//
//     private int _prevCanRewardCount = 0;
//     
//     public void OnClick()
//     {
//         UserDataManager.Instance
//         if (EventSeasonPassManager.Inst.IsShowCloseReward)
//         {
//             EventSeasonPassManager.Inst.IsShowCloseReward = false;
//             PopupManager.Show(ePopupType.SEASON_PASS_CLOSE).ContinueWith(res =>
//             {
//                 var popup = res.CastObj<PopupSeasonPassClose>();
//                 popup.SetData(EventSeasonPassManager.Inst.CloseChestGold, EventSeasonPassManager.Inst.CloseRewardBundle);
//             });
//             return;
//         }
//
//         if (EventSeasonPassManager.Inst.IsOpened)
//         {
//             if (!PDManager.Data.SeasonPass.IsShowIntro)
//             {
//                 PopupManager.Show(ePopupType.SEASON_PASS_INTRO);
//             }
//             else
//             {
//                 PopupManager.Show(ePopupType.SEASON_PASS);
//             }
//         }
//     }
//
//     public override bool IsNeedSequence(LobbyEnterInfo enterInfo)
//     {
//         if (enterInfo)
//         return EventSeasonPassManager.Inst.IsOpened && Facade.LobbySeasonpassStarCount > 0 && EventSeasonPassManager.Inst.IsUnlocked;
//     }
//
//     public override async Awaitable ShowRewardSequence(LobbyEnterInfo enterInfo)
//     {
//         //시즌패스 체크
//         if (IsNeedSequence(enterInfo))
//         {
//             ShowReward_SeasonPass));
//             await new WaitForSeconds(0.2f);
//         }
//     }
//
//     #endregion
//
//
//     #region protected
//
//     protected override void OnSeasonPassRewardAnimationEvent(string key)
//     {
//         EventSeasonPassManager.Inst.ResetUnComfirmedIconPoint();
//         base.OnSeasonPassRewardAnimationEvent(key);
//     }
//     #endregion
//
//
//     #region private
//
//     private void CheckEvent()
//     {
//         if (!EventSeasonPassManager.Inst.IsUnlocked)
//         {
//             CloseEvent();
//             return;
//         }
//
//         if (EventSeasonPassManager.Inst.IsOpened)
//         {
//             OpenEvent();
//         }
//         else
//         {
//             CloseEvent();
//         }
//     }
//
//     private void UpdateView()
//     {
//         var lockStage = (int) SpecCall.Option(eOption.LOCK_SEASONPASS);
//         bool isLock = Facade.stage < lockStage;
//
//         var canRewardCount = EventSeasonPassManager.Inst.NormalDatas.Count(x => x.CanIconReward);
//         if (PDManager.Data.SeasonPass.IsPremium)
//         {
//             canRewardCount += EventSeasonPassManager.Inst.PremiumDatas.Count(x => x.CanIconReward);
//         }
//
//         if (canRewardCount > 0 && !isLock)
//         {
//             goRedDot.SetActive(true);
//             txtRedDot.text = canRewardCount.ToString();
//             idleParticle.SetActive(false);
//             rewardParticle.SetActive(true);
//         }
//         else
//         {
//             goRedDot.SetActive(false);
//             idleParticle.SetActive(true);
//             rewardParticle.SetActive(false);
//         }
//
//         if (canRewardCount > _prevCanRewardCount)
//         {
//             goDone.SetActive(true);
//         }
//         else
//         {
//             goDone.SetActive(false);
//         }
//
//         _prevCanRewardCount = canRewardCount;
//
//         var curLevel = PDManager.Data.SeasonPass.Level;
//         bool isMaxLevel = curLevel >= EventSeasonPassManager.Inst.MaxLevel;
//         if (isMaxLevel)
//         {
//             imgGauge.fillAmount = (float) PDManager.Data.SeasonPass.GetChestGauge() / (int) SpecCall.Option(eOption.SEASONPASS_CHEST_UNIT_POINT);
//         }
//         else
//         {
//             var curData = EventSeasonPassManager.Inst.NormalDatas.FirstOrDefault(x => x.Spec.Order == curLevel);
//             var nextData = EventSeasonPassManager.Inst.NormalDatas.FirstOrDefault(x => x.Spec.Order == curLevel + 1);
//             var curPoint = PDManager.Data.SeasonPass.IconPoint;
//             var curSpecPoint = curData == null ? 0 : curData.Spec.RequiredPoint;
//
//             imgGauge.fillAmount = (float) (curPoint - curSpecPoint) / (nextData.Spec.RequiredPoint - curSpecPoint);
//         }
//
//         goActive.SetActiveGo(!isLock);
//         goLock.SetActiveGo(isLock);
//
//         txtLock.text = $"Lv. {lockStage}";
//     }
//
//     private async Awaitable ShowReward_SeasonPass(LobbyEnterInfo enterInfo)
//     {
//         goReward.SetActive(true);
//
//         animReward.SetTrigger("Play");
//         SoundManager.PlayLobbySFX("sfx_seasonpass_reward");
//
//         txtRewards[0].text = $"+{enterInfo.starCount}";
//         txtRewards[1].text = $"+{enterInfo.starCount * 2}";
//
//         await Awaitable.WaitForSecondsAsync(2.0f);
//
//         goReward.SetActive(false);
//     }
// }
