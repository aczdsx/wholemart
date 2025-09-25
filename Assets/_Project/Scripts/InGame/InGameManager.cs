using System.Collections.Generic;
using EPOOutline;
using RabbitDog.UIManagements;
using UnityEngine;
using WholeMart.InGame.State;
using WholeMart.InGame.Touch;
using WholeMart.StateMachine;

namespace WholeMart.InGame
{
    public class InGameManager : MonoBehaviour, IStateMachine, ITouchBlocker, ISelectableBlocker
    {
        public static InGameManager Instance { get; private set; }
        
        [SerializeField] private InGameContext context;

        private Outliner[] outliners;
        private float baseOrthoSize = 12f;   // 9:20 기준 사이즈
        private float baseAspectHeight = 20f;
        private float baseAspectWidth = 9f;

        private StateBase flowState = null;
        public StateBase CurrentFlowState { get => flowState; }
        Queue<StateBase> nextStates = new Queue<StateBase>();

        public InGameContext Context => context;
        private Camera mainCamera;
        public static Camera MainCamera => Instance.mainCamera;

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
            Instance = this;
            
            mainCamera = Camera.main;

            outliners = new []
            {
                MainCamera.GetComponent<Outliner>(),
                context.Tutorial.TutorialCamera.GetComponent<Outliner>(),
            };
            
            TouchManager.AddBlocker(this);
            SelectableBlockerManager.Instance.AddBlocker(this);
            
            float aspect = (float)Screen.width / Screen.height;
            float currentHeight = baseAspectWidth / aspect; // 9:20 → 높이를 20으로 정의한 것과 동일

            // 세로가 늘어날 경우에만 사이즈 늘림, 가로로 늘어날 경우는 고정
            float newSize = baseOrthoSize * (currentHeight / baseAspectHeight);
            if (currentHeight < baseAspectHeight)
                newSize = baseOrthoSize;

            MainCamera.orthographicSize = newSize;
            context.Tutorial.TutorialCamera.orthographicSize = newSize;
        }

        protected void OnDestroy()
        {
            Instance = null;
            TouchManager.RemoveBlocker(this);
            SelectableBlockerManager.Instance.RemoveBlocker(this);
        }

        protected void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                context.OnClickPause();
            }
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
