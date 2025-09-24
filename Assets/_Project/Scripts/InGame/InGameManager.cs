using System;
using System.Collections.Generic;
using System.Linq;
using EPOOutline;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using UnityEngine;
using UnityEngine.SceneManagement;
using WholeMart.Common;
using WholeMart.InGame.Effect;
using WholeMart.InGame.Effects;
using WholeMart.InGame.Prop;
using WholeMart.InGame.State;
using WholeMart.InGame.Touch;
using WholeMart.Pool;
using WholeMart.StateMachine;

namespace WholeMart.InGame
{
    public class InGameManager : MonoBehaviour, IStateMachine, ITouchBlocker, ISelectableBlocker
    {
        public static InGameManager Instance { get; private set; }
        
        [SerializeField] private Env env;
        [SerializeField] private InGameContext context;
        [SerializeField] private Outliner[] outliners;

        private float baseOrthoSize = 12f;   // 9:20 기준 사이즈
        private float baseAspectHeight = 20f;
        private float baseAspectWidth = 9f;

        private StateBase flowState = null;
        public StateBase CurrentFlowState { get => flowState; }
        Queue<StateBase> nextStates = new Queue<StateBase>();

        public InGameContext Context => context;

        // private Dictionary<eGameEventType, int> additionalGameEventCount = new Dictionary<eGameEventType, int>();
        // public int GetAdditionalGameEventCount(eGameEventType eventType)
        // {
        //     return additionalGameEventCount.GetValueOrDefault(eventType, 0);
        // }
        // public void AddAdditionalGameEventCount(eGameEventType eventType, int count)
        // {
        //     if (!additionalGameEventCount.TryAdd(eventType, count))
        //     {
        //         additionalGameEventCount[eventType] += count;
        //     }
        // }

        protected void Awake()
        {
            env.Deactivate();
            Instance = this;
            TouchManager.AddBlocker(this);
        }

        protected void OnDestroy()
        {
            Instance = null;
            TouchManager.RemoveBlocker(this);
        }

        protected void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                context.OnClickPause();
            }
        }

        public async Awaitable<bool> StartScene()
        {
            InGameEnterInfo enterInfo = null;
            enterInfo = await MakeInGameEnterInfo();
            if (enterInfo == null)
            {
                return false;
            }

            StartSceneInternal(enterInfo).Forget();
            return true;
        }

        private async Awaitable StartSceneInternal(InGameEnterInfo enterInfo)
        {
            // Facade.IsGameStart = true;
            // Facade.IsPrevClearGame = false;
            env.Activate();

            float aspect = (float)Screen.width / Screen.height;
            float currentHeight = baseAspectWidth / aspect; // 9:20 → 높이를 20으로 정의한 것과 동일

            // 세로가 늘어날 경우에만 사이즈 늘림, 가로로 늘어날 경우는 고정
            float newSize = baseOrthoSize * (currentHeight / baseAspectHeight);
            if (currentHeight < baseAspectHeight)
                newSize = baseOrthoSize;

            env.MainCamera.orthographicSize = newSize;
            context.Tutorial.TutorialCamera.orthographicSize = newSize;

            // SceneManager.SetActiveScene(SceneManager.GetSceneByName("Game"));
            // await LobbyManager.Inst.Hide();

            if (AdNetworkManager.Instance.IsUnlockInterstitialAd())
            {
                // PDManager.Data.Info.AddAdStagePlayCount();
                // PDManager.SaveImmediately();
            }

            //앱이벤트
            // LogManager.play_count();
            SelectableBlockerManager.Instance.AddBlocker(this);
            context.Initialize(enterInfo);
            context.SendAppEventStageStart();

            PropLoader.Instance.UnloadAllProps();
            var awaitable1 = PropLoader.Instance.LoadProps(context.EnterInfo.StageInfo);
            var awaitable2 = GameObjectPoolManager.PreloadPool<InGamePropMerger>(GameObjectPoolType.InGamePropMerger);
            var awaitable3 = GameObjectPoolManager.PreloadPool<Transform>(GameObjectPoolType.InGameWindBlower);
            var awaitable4 = GameObjectPoolManager.PreloadPool<UIEffectMoverFromWorld>(GameObjectPoolType.InGameTimeObject);

            // 0.5초 고정대기
            await Awaitable.WaitForSecondsAsync(0.5f);

            await awaitable1;
            await awaitable2;
            await awaitable3;
            await awaitable4;

            // PopupManager.DestroyAll();
            context.InitializeInGameUI();

            flowState = new FlowStateInGameStart();
            flowState.StateSetup(this);
            flowState.StateInit(context);
            flowState.StateStart();
        }

        public async Awaitable<bool> StartSceneFromSnapshot(InGameSnapshot snapshot)
        {
            if (snapshot == null)
                return false;

            // if (!(Facade.CurrentScreenFadeInOut?.IsShown ?? false))
            // {
            //     Facade.CurrentScreenFadeInOut = Facade.ScreenFadeInOutLoading;
            //     Facade.CurrentScreenFadeInOut.FadeOut(Color.black);
            // }
            //
            // Facade.IsGameStart = true;
            // Facade.IsPrevClearGame = false;
            env.Activate();
            // SceneManager.SetActiveScene(SceneManager.GetSceneByName("Game"));
            // await LobbyManager.Inst.Hide();

            // EnterInfo 생성 (서버 호출 없이)
            // var stageInfo = Facade.Spec.StageInfo.Get(snapshot.stageId);
            // if (stageInfo == null)
            // {
            //     Debug.LogError($"[InGameManager] StartSceneFromSnapshot: invalid stage {snapshot.stageId}");
            //     Facade.CurrentScreenFadeInOut.FadeIn(Color.black);
            //     return false;
            // }

            // var enterInfo = new InGameEnterInfo
            // {
            //     StageInfo = stageInfo,
            //     Boosters = System.Array.Empty<eItem>(),
            //     IsAdBoost = false,
            //     CurrentStreakCount = 0,
            //     CurrentChallengeInfo = new InGameChallengeInfo
            //     {
            //         ChallengeId = snapshot.challenge.ChallengeId,
            //         PropType = snapshot.challenge.PropType,
            //         PropCount = snapshot.challenge.PropCount,
            //     },
            //     IsInfHeart = PDManager.Data?.Stage?.IsUseHeartInPlaying ?? false,
            // };

            SelectableBlockerManager.Instance.AddBlocker(this);
            // context.Initialize(enterInfo);

            // 프리로드 (스테이지 프랍 + 특수 프랍)
            PropLoader.Instance.UnloadAllProps();
            var propTypes = snapshot.props.Select(x => x.type).Distinct().ToArray();
            var pre1 = PropLoader.Instance.LoadProps(propTypes);
            var pre2 = GameObjectPoolManager.PreloadPool<InGamePropMerger>(GameObjectPoolType.InGamePropMerger);
            var pre3 = GameObjectPoolManager.PreloadPool<Transform>(GameObjectPoolType.InGameWindBlower);
            var pre4 = GameObjectPoolManager.PreloadPool<UIEffectMoverFromWorld>(GameObjectPoolType.InGameTimeObject);

            await pre1; await pre2; await pre3; await pre4;

            // 스냅샷을 먼저 적용(프랍 생성/배치 포함)한 뒤 UI 초기화
            await context.ApplySnapshot(snapshot);
            // PopupManager.DestroyAll();
            context.InitializeInGameUI();
            // 스냅샷 적용 후 슬롯 프랍이 모두 안정화될 때까지 대기
            await context.WaitUntilSlotsStable(0f, 5f);
            context.SetIsRestoringSnapshot(false);
            // Facade.CurrentScreenFadeInOut.FadeIn(Color.black);

            // 안정화 후 바로 플레이 상태로 진입
            flowState = new FlowStateInGamePlay();
            flowState.StateSetup(this);
            flowState.StateInit(context);
            flowState.StateStart();

            SoundManager.PlayInGameBGM();
            return true;
        }

        public void EndScene()
        {
            GameObjectPoolManager.Clear();
            SelectableBlockerManager.Instance.RemoveBlocker(this);
            // Facade.CurrentScreenFadeInOut = Facade.ScreenFadeInOutLoading;
            // Facade.CurrentScreenFadeInOut.FadeOut(Color.black, () =>
            // {
            //     //인터스티셜 광고 시도
            //     AdNetworkManager.Inst.TryShowInterstitialAd("StageExit");
            //
            //     Facade.IsGameStart = false;
            //     flowState.StateEnd(true);
            //     flowState = null;
            //     env.Deactivate();
            //     context.Reset();
            //     nextStates.Clear();
            //
            //     //배속 초기화
            //     TimeSystem.Inst.SetTimeScaleDefaultAll();
            //
            //     //다이나믹 밸런스 갱신
            //     DynamicBalanceManager.Inst.UpdateBalance();
            //
            //     //레드닷 갱신
            //     RedDotManager.Inst.AddRequest(eRedDotFlag.ALL);
            //
            //     //상품 언락 조건 체크
            //     ShopUnlockManager.Inst.CheckAll();
            //
            //     //메모리 초기화
            //     Utils.CleanUpMemory().Forget();
            //
            //     LobbyManager.Inst.Show();
            // });
        }

        public void RestartScene()
        {
            GameObjectPoolManager.Clear();
            SelectableBlockerManager.Instance.RemoveBlocker(this);
            // Facade.CurrentScreenFadeInOut = Facade.ScreenFadeInOutLoading;
            // Facade.CurrentScreenFadeInOut.FadeOut(Color.black, () =>
            // {
                // Facade.IsGameStart = false;
                // env.SetActive(false);
                context.Reset();
                nextStates.Clear();
                flowState = null;
                StartScene().Forget();
            // });
        }

        public void Update()
        {
            if (flowState == null)
                return;

            flowState.StateRunning(Time.deltaTime);

            if (nextStates.Count > 0)
            {
                var nextState = nextStates.Dequeue();
                flowState.StateEnd(false);
                flowState = nextState;
                flowState.StateInit(context);
                flowState.StateStart();
            }
        }

        private async Awaitable<InGameEnterInfo> MakeInGameEnterInfo()
        {
            var boostList = new List<uint>();
            // foreach (eItem itemId in Facade.CurrentBoostList)
            // {
            //     if (itemId == eItem.BOOST_TIMEUP && !TimeContentManager.Inst.HasTimeBoost(eTimeBoostType.INF_BOOST_TIME) && Facade.stage != (int) SpecCall.Option(eOption.LOCK_BOOST_TIMEUP))
            //     {
            //         boostList.Add((uint) itemId);
            //     }
            //
            //     if (itemId == eItem.BOOST_SIZEUP && !TimeContentManager.Inst.HasTimeBoost(eTimeBoostType.INF_BOOST_SIZE) && Facade.stage != (int) SpecCall.Option(eOption.LOCK_BOOST_SIZEUP))
            //     {
            //         boostList.Add((uint) itemId);
            //     }
            // }
            //
            // TimeContentManager.Inst.UpdateBoost();
            // var isInfHeart = TimeContentManager.Inst.HasTimeBoost(eTimeBoostType.INF_HEART);
            //
            // MainStageStartResponse res = await GrpcManager.Instance.MainStage.StartAsync(Facade.stage, boostList, "StageStart", $"Stage_{Facade.stage.Value}");
            // if (res.IsError)
            // {
            //     PopupManager.Inst.ShowNetworkErrorPopup("NetworkError_Desc".Localize(), (int) res.Status.Code).Forget();
            //     Debug.LogError($"[{GetType()}::StartToServer] MainStage::StartAsync error");
            //     return null;
            // }
            //
            // //마일스톤 아이템
            // InGameChallengeInfo challengeInfo = default;
            // if (EventMileStoneManager.Inst.IsOpened && Facade.stage >= (int) SpecCall.Option(eOption.LOCK_MILESTONE))
            // {
            //     challengeInfo = new InGameChallengeInfo
            //     {
            //         ChallengeId = EventMileStoneManager.Inst.SpecEvent.EventId,
            //         PropType = PropType.Ticket_1 + EventMileStoneManager.Inst.SpecEvent.ArgA,
            //         PropCount = UnityEngine.Random.Range(2, 5),
            //     };
            // }
            //
            // ItemSystem.CatchInventoryFlowResponse(res.InventoryFlow);
            //
            // PDManager.Data.Stage.StartPlaying(!isInfHeart);
            // PDManager.SaveImmediately();
            //
            // var isAdBoost = Facade.IsAdBoost;
            // Facade.IsAdBoost = false;
            //
            // IStageInfo stageInfo = Facade.Spec.StageInfo.Get(Facade.stage);
            // if (ABTestWrapper.Inst.GetGroup() == ABTestGroup.A)
            // {
            //     stageInfo = Facade.Spec.StageInfo_A.Get(Facade.stage);
            // }
            // else if (ABTestWrapper.Inst.GetGroup() == ABTestGroup.B)
            // {
            //     stageInfo = Facade.Spec.StageInfo_B.Get(Facade.stage);
            // }
            // else if (ABTestWrapper.Inst.GetGroup() == ABTestGroup.C)
            // {
            //     stageInfo = Facade.Spec.StageInfo_C.Get(Facade.stage);
            // }

            return new InGameEnterInfo
            {
                // StageInfo = stageInfo,
                // Boosters = Facade.CurrentBoostList.ToArray(),
                // IsAdBoost = isAdBoost,
                // CurrentStreakCount = (int)ItemSystem.GetAmount(eItem.WINNING_STREAK),
                // CurrentChallengeInfo = challengeInfo,
                // IsInfHeart = isInfHeart,
            };
        }

        #region IStateMachine
        T IStateMachine.AddNextState<T>()
        {
            var state = new T();
            state.StateSetup(this);
            nextStates.Enqueue(state);
            return state;
        }
        #endregion

        #region ITouchBlocker
        bool ITouchBlocker.IsAllowListener(string listenerName)
        {
            return flowState is FlowStateInGamePlay;
        }

        void ITouchBlocker.OnClicked(string buttonName)
        {

        }
        #endregion

        #region ISectableBlocker
        bool ISelectableBlocker.IsAllowSelectable(string selectableName)
        {
            // 일시정지버튼에 대해서만 허용여부 처리하면 됨
            if (selectableName == "Btn_Pause")
            {
                return flowState is FlowStateInGamePlay;
            }

            return true;
        }

        void ISelectableBlocker.OnClicked(string selectableName)
        {
        }

        public int GetPriority() => 0;
        #endregion

#if __SRD
        public void ForceClearStage()
        {
            if (flowState is FlowStateInGamePlay)
            {
                for (var i = 0; i < context.AllProps.Count; i++)
                {
                    var inGameProp = context.AllProps[i];
                    if (inGameProp == null || inGameProp.IsDestroyed)
                        continue;
                    inGameProp.RemoveFromItem();
                }
            }
        }

        public void ForceFailStage()
        {
            if (flowState is FlowStateInGamePlay)
            {
                context.DecreaseLimitTime(context.LimitTime);
            }
        }
#endif

        private int outlinerEnableCount = 0;
        public void EnableOutliner()
        {
            outlinerEnableCount++;
            if (outlinerEnableCount == 1)
            {
                foreach (var outliner in outliners)
                {
                    outliner.enabled = true;
                }
            }
        }

        public void DisableOutliner()
        {
            outlinerEnableCount--;
            if (outlinerEnableCount <= 0)
            {
                outlinerEnableCount = 0;
                foreach (var outliner in outliners)
                {
                    outliner.enabled = false;
                }
            }
        }
    }
}
