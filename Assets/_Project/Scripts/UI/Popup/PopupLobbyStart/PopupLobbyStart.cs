using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Text;
using RabbitDog.UIManagements;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using WholeMart.Common;

namespace WholeMart.UI
{
    [RegisterUILayer(UILayerType.Popup, "Prefabs/UI/Popup/PopupLobbyStart.prefab")]
    public class PopupLobbyStart : UILayer
    {
        [Serializable]
        public class TitleInfo
        {
            public TMP_Text txtStage;
            public GameObject panel;
        }
        [SerializeField] private SerializableDictionary<Difficulty, TitleInfo> titleInfoDict;
        [SerializeField] private Transform trButtonRoot;
        [SerializeField] private GameObject goWinningStreakLock;
        [SerializeField] private TMP_Text txtWinningStreakUnlockLevel;
        [SerializeField] private GameObject winningStreakImgRoot;
        [SerializeField] private AssetReferenceT<GameObject>[] winningStreakImgRefs;
        [SerializeField] private GameObject goPlayWithAdBtn;
        [SerializeField] private TMP_Text adRemainText;
        [SerializeField] private GameObject goAdRemainRoot;
        [SerializeField] private GameObject goFreeAd;
        [SerializeField] private List<GameObject> goWinningStreakBars;
        [SerializeField] private TMP_Text txtWinCount;
        // [Header("부스터")]
        // [SerializeField] private LobbyBoostView lobbyBoostView;
        [Header("마일스톤")]
        [SerializeField] private List<GameObject> goMultMileStones;
        [SerializeField] private TMP_Text txtMileStoneBoostTime;

        public static List<AssetType> BoostList = new List<AssetType>();

        public Transform TrButtonRoot => trButtonRoot;
        public Transform TrButtonHard => titleInfoDict[Difficulty.Hard].panel.transform;
        // public LobbyBoostView LobbyBoostView => lobbyBoostView;

        private AsyncOperationHandle<GameObject> _winningStreakImgHandle;

        public GameObject GoPlayWithAdBtn => goPlayWithAdBtn;


        protected override void OnPreEnter(object param)
        {
            // if (LobbySequenceManager.Inst.IsLobbySequencePlaying)
            //     canvas.sortingOrder = 10001;
            // else
            //     canvas.sortingOrder = 10;

            // BoostList.Clear();
            UpdateView();

            // TutorialManager.Inst.CheckTutorial();
        }

        protected override void OnPreExit()
        {
            base.OnPreExit();
            _winningStreakImgHandle.Release();
        }
        private void UpdateView()
        {
            var winStreak = UserDataManager.Instance.GetBasicData().WinStreak;
            var maxWinningStreak = SpecDataManager.Instance.SpecStreak.All.Max(x => x.streak_step);
            winStreak = Mathf.Clamp(winStreak, 0, maxWinningStreak);
            var streak = SpecDataManager.Instance.GetByWinningStreak(winStreak);
            
            foreach (var go in goWinningStreakBars)
            {
                var idx = goWinningStreakBars.IndexOf(go);
                go.SetActive(idx < winStreak);
            }

            _winningStreakImgHandle = winningStreakImgRefs[winStreak].InstantiateAsync(winningStreakImgRoot.transform);

            txtWinCount.text = $"{winStreak}/{maxWinningStreak}";

            var stageInfo = SpecDataManager.Instance.SpecStageInfo.Get(UserDataManager.Instance.GetStageData().NextStage);
            titleInfoDict[stageInfo.Difficulty].txtStage.text = ZString.Format("{0} {1}", "LobbyHome_Level".Localize(), stageInfo.StageId);
            foreach (var info in titleInfoDict)
            {
                info.Value.panel.SetActive(info.Key == stageInfo.Difficulty);
            }

            goWinningStreakLock.SetActive(stageInfo.StageId < (int) SpecOptionDict.LockStageWinningStreak);
            txtWinningStreakUnlockLevel.SetText(ZString.Format("PopupLobbyStart_WinningStreakLock".Localize(), SpecOptionDict.LockStageWinningStreak));

            for (int iter = 0; iter < goMultMileStones.Count; iter++)
            {
                // goMultMileStones[iter].SetActive(TimeContentManager.Inst.HasTimeBoost(eTimeBoostType.MULT_MILESTONE));
            }

            // UpdateTimer();

            // var adRemainCount = PeriodicHelper.GetRemainCount(ePeriodicId.AdRocket);
            // var isAdOn = Facade.stage >= (int) SpecCall.Option(eOption.LOCK_AD_BOOSTER) && adRemainCount > 0;
            // var isFree = !PDManager.Data.Tutorial.HasId(eTutorialType.BOOSTER_AD_ROCKET);
            // goPlayWithAdBtn.SetActiveGo(isAdOn);
            // goFreeAd.SetActiveGo(isFree);
            // goAdRemainRoot.SetActiveGo(!isFree);
            // adRemainText.SetTextFormat("{0}/{1}", adRemainCount, (int) SpecCall.Option(eOption.AD_BOOSTER_DAILY_COUNT));
        }
        
//         public static bool StartGame(Action successAction = null, Action failAction = null)
//         {
//             if (ItemSystem.GetAmount(eItem.HEART) <= 0 && !TimeContentManager.Inst.HasTimeBoost(eTimeBoostType.INF_HEART))
//             {
//                 PopupManager.Show(ePopupType.LOBBY_HEART_BUY);
//                 return false;
//             }
//
//             Facade.CurrentBoostList.Clear();
//             Facade.CurrentBoostList.AddRange(BoostList);
//             BoostList.Clear();
//
//             if (InGameManager.CheckStartConsumedItems())
//             {
// #if WHOLE_MART
//             WholeMart.InGame.InGameManager.Inst.StartScene().ContinueWith(complete =>
//             {
//                 if (!complete)
//                 {
//                     failAction?.Invoke();
//                 }
//                 else
//                 {
//                     successAction?.Invoke();
//                 }
//             });
// #else
//                 InGameManager.Inst.StartBattle();
// #endif
//                 return true;
//             }
//
//             return false;
//         }
//
//         public void OnClickStart()
//         {
//             if (!StartGame(Hide, () => graphicRaycaster.enabled = true))
//                 graphicRaycaster.enabled = true;
//         }
//
//         public void OnClickAdStart()
//         {
//             if (ItemSystem.GetAmount(eItem.HEART) <= 0 && !TimeContentManager.Inst.HasTimeBoost(eTimeBoostType.INF_HEART))
//             {
//                 PopupManager.Show(ePopupType.LOBBY_HEART_BUY);
//                 return;
//             }
//
//             var isFree = !PDManager.Data.Tutorial.HasId(eTutorialType.BOOSTER_AD_ROCKET);
//             if (isFree)
//             {
//                 Facade.IsAdBoost = true;
//                 OnClickStart();
//                 return;
//             }
//
//             AdNetworkManager.Inst.ShowRewardAd("LobbyStart_AdStart", (success) =>
//             {
//                 if (success)
//                 {
//                     PeriodicHelper.AddCount(ePeriodicId.AdRocket);
//                     PDManager.SaveImmediately();
//                     LogManager.AD_REWARD("RewardedAd", "LobbyStart_AdStart", "Ad_RocketBooster", "1");
//                     Facade.IsAdBoost = true;
//                     OnClickStart();
//                 }
//             });
//         }
//
//         public void OnClickGuide()
//         {
//             
//             PopupManager.Show(ePopupType.LOBBY_START_INTRO).ContinueWith(p =>
//             {
//                 if (TutorialManager.Inst.IsPlaying && TutorialManager.Inst.CurPlayingTutorial.tutorialType == eTutorialType.WINNING_STREAK)
//                 {
//                     TutorialManager.Inst.PlayNextStep();
//                 }
//
//                 p.CastObj<PopupLobbyStartIntro>().SetStartCallback(OnClickStart);
//             });
//         }
    }
}
