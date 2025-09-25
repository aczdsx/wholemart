using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Text;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using WholeMart.Common;
using WholeMart.InGame;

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
        [SerializeField] private PreBoosterNode[] preBoosterNodes;
        [SerializeField] private List<GameObject> goMultMileStones;
        [SerializeField] private TMP_Text txtMileStoneBoostTime;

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
                goMultMileStones[iter].SetActive(TimerManager.Instance.IsRunning(TimerType.MultiplierMilestone));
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
        
        public void OnClickStart()
        {
            var boosterDict = new Dictionary<AssetType, bool>();
            foreach (var node in preBoosterNodes)
            {
                if (node.isSelected)
                {
                    boosterDict.Add(node.AssetType, node.IsInfinite);
                }
            }
            var result = InGameStarter.MakeInGameEnterInfo(boosterDict, out var enterInfo);
            if (result is InGameStarter.MakeResult.NotEnoughPreBooster1 or InGameStarter.MakeResult.NotEnoughPreBooster2)
                return;

            if (result == InGameStarter.MakeResult.NotEnoughHeart)
            {
                // SceneUILayerManager.Instance.PushUILayerAsync<>()
                return;
            }

            InGameStarter.StartScene(enterInfo);
        }

        public void OnClickAdStart()
        {
            // if (ItemSystem.GetAmount(eItem.HEART) <= 0 && !TimeContentManager.Inst.HasTimeBoost(eTimeBoostType.INF_HEART))
            // {
            //     PopupManager.Show(ePopupType.LOBBY_HEART_BUY);
            //     return;
            // }
            //
            // var isFree = !PDManager.Data.Tutorial.HasId(eTutorialType.BOOSTER_AD_ROCKET);
            // if (isFree)
            // {
            //     Facade.IsAdBoost = true;
            //     OnClickStart();
            //     return;
            // }
            //
            // AdNetworkManager.Inst.ShowRewardAd("LobbyStart_AdStart", (success) =>
            // {
            //     if (success)
            //     {
            //         PeriodicHelper.AddCount(ePeriodicId.AdRocket);
            //         PDManager.SaveImmediately();
            //         LogManager.AD_REWARD("RewardedAd", "LobbyStart_AdStart", "Ad_RocketBooster", "1");
            //         Facade.IsAdBoost = true;
            //         OnClickStart();
            //     }
            // });
        }

        public void OnClickGuide()
        {
            SceneUILayerManager.Instance.PushUILayerAsync<PopupWinningStreakInfo>().Forget();
            // PopupManager.Show(ePopupType.LOBBY_START_INTRO).ContinueWith(p =>
            // {
            //     if (TutorialManager.Inst.IsPlaying && TutorialManager.Inst.CurPlayingTutorial.tutorialType == eTutorialType.WINNING_STREAK)
            //     {
            //         TutorialManager.Inst.PlayNextStep();
            //     }
            //
            //     p.CastObj<PopupWinningStreakInfo>().SetStartCallback(OnClickStart);
            // });
        }
    }
}
