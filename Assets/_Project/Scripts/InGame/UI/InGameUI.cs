using System;
using Cysharp.Text;
using UnityEngine;
using R3;
using RabbitDog.UIManagements;
using TMPro;
using WholeMart.Common;

namespace WholeMart.InGame.UI
{
    [RegisterUILayer(UILayerType.Cover, "Prefabs/InGame/InGameUI.prefab")]
    [RegisterScene("InGame", "Scenes/InGame.unity", typeof(InGameUI))]
    public class InGameUI : UILayer
    {
        [Serializable]
        public class DifficultyDict : SerializableDictionary<Difficulty, GameObject> {}

        [SerializeField] private Canvas inGameUICanvas;
        [SerializeField] private TMP_Text level;
        [SerializeField] private DifficultyDict difficultySwitch;
        [SerializeField] private TimerNode timerNode;
        [SerializeField] private InGameMissionUI missionUIOrigin;
        [SerializeField] private TicketNode ticket;
        [SerializeField] private BoosterNode[] boosterNodes;
        [SerializeField] private HudItemFreezingBeam hudItemFreezingBeam;
        [SerializeField] private GameObject timeWarningEffect;
        [SerializeField] private GameObject pauseButton;

        private InGameMissionUI[] missionUIs;

        public Canvas InGameUICanvas => inGameUICanvas;

        public TimerNode TimerNode => timerNode;

        public TicketNode TicketNode => ticket;

        public HudItemFreezingBeam HudItemFreezingBeam => hudItemFreezingBeam;
        public GameObject TimeWarningEffect => timeWarningEffect;

        protected override void Awake()
        {
            base.Awake();
            gameObject.SetActive(false);
        }

        public void Initialize(InGameContext context)
        {
            var missions = context.Missions;
            missionUIs = new InGameMissionUI[missions.Count];
            for (var i = 0; i < missions.Count; i++)
            {
                GameObject missionUIGo = Instantiate(missionUIOrigin.gameObject, missionUIOrigin.transform.parent);
                var missionUI = missionUIGo.GetComponent<InGameMissionUI>();
                missionUI.Initialize(missions[i]);
                missionUIGo.SetActive(!missions[i].IsComplete);
                missionUIs[i] = missionUI;
            }

            timerNode.Initialize(context);

            foreach (var boosterNode in boosterNodes)
            {
                boosterNode.Initialize(context);
            }

            foreach (var (difficulty, go) in difficultySwitch)
            {
                go.SetActive(difficulty == context.EnterInfo.StageInfo.Difficulty);
            }
            level.SetTextFormat("LobbyPack_Level".Localize(), context.CurrentLevel);

            context.Events.OnMissionChanged.Subscribe(UpdateMission).AddTo(ref context.DisposableBag);

            if (context.EnterInfo.CurrentChallengeInfo.PropCount > 0)
            {
                ticket.SetTicketIcon(context.EnterInfo.CurrentChallengeInfo.PropType);
                UpdateTicket(context.TicketGatheredCount);
                context.Events.OnTicketGathered.Subscribe(UpdateTicket).AddTo(ref context.DisposableBag);
            }

            pauseButton.SetActive(context.EnterInfo.StageInfo.StageId >= 3);

            gameObject.SetActive(true);
        }

        public void Reset()
        {
            if (gameObject == null)
                return;

            if (missionUIs != null)
            {
                foreach (var missionUI in missionUIs)
                {
                    Destroy(missionUI.gameObject);
                }
            }
            missionUIs = null;
            timerNode.Reset();
            TicketNode.SetCount(0);
            gameObject.SetActive(false);
            for (var i = 0; i < boosterNodes.Length; i++)
            {
                var boosterNode = boosterNodes[i];
                boosterNode.Reset();
            }
        }

        private void UpdateMission((InGameMission mission, int delta) data)
        {
            var (mission, delta) = data;
            foreach (var missionUI in missionUIs)
            {
                if (missionUI.MissionPropType == mission.PropType)
                {
                    missionUI.UpdateUI(mission, delta);
                    break;
                }
            }
        }

        private void UpdateTicket(int count)
        {
            ticket.SetCount(count);
        }

        /// <summary>
        /// ticketsTarget(UI)의 화면 위치에 ticketsFakeTarget(월드)을 위치시킵니다. y축은 유지합니다.
        /// </summary>
        public void UpdateFakeTicketNode(Transform fakeTicketNode)
        {
            var camera = Env.Current.MainCamera;
            // UI 요소의 화면상 위치를 구합니다
            Vector3 screenPos = RectTransformUtility.WorldToScreenPoint(null, TicketNode.Target.position);

            // 화면상 위치를 월드 좌표로 변환합니다
            Vector3 worldPos = camera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, camera.transform.position.y - 5f)); // 10은 카메라로부터의 거리

            // 새 위치 적용
            fakeTicketNode.position = worldPos;
        }

    }
}
