using System;
using System.Collections.Generic;
using R3;
using UnityEngine;
using WholeMart.InGame.Prop;
using WholeMart.InGame.Slot;
using WholeMart.InGame.Tutorial;
using WholeMart.InGame.UI;

namespace WholeMart.InGame
{
    public partial class InGameContext : MonoBehaviour
    {
        public class InGameEventPublisher : IDisposable
        {
            public readonly Subject<(InGameMission mission, int delta)> MissionChangedSubject = new();
            public readonly Subject<int> TicketGatheredSubject = new();
            public readonly Subject<PropBase> PropClickedSubject = new();
            public readonly Subject<(InGameNormalProp, bool)> PropSlottedSubject = new();
            public readonly Subject<InGameNormalProp[]> PropMergedSubject = new();
            public readonly Subject<InGameNormalProp> PropPoppedSubject = new();
            public readonly Subject<AssetType> BoosterUsedSubject = new();
            public readonly ReactiveProperty<bool> PropClickBlocked = new(false);

            public void Dispose()
            {
                MissionChangedSubject?.Dispose();
                TicketGatheredSubject?.Dispose();
                PropClickedSubject?.Dispose();
                PropSlottedSubject?.Dispose();
                PropMergedSubject?.Dispose();
                PropPoppedSubject?.Dispose();
                BoosterUsedSubject?.Dispose();
                PropClickBlocked?.Dispose();
            }
        }

        public class InGameEvents
        {
            public Observable<(InGameMission mission, int delta)> OnMissionChanged;
            public Observable<int> OnTicketGathered;
            public Observable<PropBase> OnPropClicked;
            public Observable<(InGameNormalProp, bool)> OnPropSlotted;
            public Observable<InGameNormalProp[]> OnPropMerged;
            public Observable<InGameNormalProp> OnPropPopped;
            public Observable<AssetType> OnBoosterUsed;
            public ReadOnlyReactiveProperty<bool> PropClickBlocked;

            public InGameEvents(InGameEventPublisher eventSource)
            {
                PropClickBlocked = eventSource.PropClickBlocked;
                OnMissionChanged = eventSource.MissionChangedSubject;
                OnTicketGathered = eventSource.TicketGatheredSubject;
                OnPropClicked = eventSource.PropClickedSubject.Where(PropClickBlocked, (_, blocked) => !blocked.CurrentValue);
                OnPropSlotted = eventSource.PropSlottedSubject;
                OnPropMerged = eventSource.PropMergedSubject;
                OnPropPopped = eventSource.PropPoppedSubject;
                OnBoosterUsed = eventSource.BoosterUsedSubject;
            }
        }

        [SerializeField] private Transform stageRoot;
        [SerializeField] private InGameSlotController slotController;
        [SerializeField] private BoosterNode[] boosterNodes;
        [SerializeField] private InGameTutorial tutorial;
        [SerializeField] private BoxCollider createArea;
        [SerializeField] private Transform fakeTicketNode;

        public InGameEventPublisher EventPublisher { get; private set; }
        public InGameEvents Events { get; private set; }

        public Transform StageRoot => stageRoot;
        public InGameSlotController SlotController => slotController;
        public InGameTutorial Tutorial => tutorial;
        
        private UI.InGameMain inGameMain;
        public UI.InGameMain InGameMain => inGameMain;
        public Transform FakeTicketNode => fakeTicketNode;

        private System.Random globalRandom;
        public System.Random GlobalRandom => globalRandom;

        public int CurrentLevel => EnterInfo?.StageInfo?.StageId ?? 0;

        private List<InGameNormalProp> allProps;
        public IReadOnlyList<InGameNormalProp> AllProps => allProps;

        private List<PropBase> allSpecialProps;
        public IReadOnlyList<PropBase> AllSpecialProps => allSpecialProps;

        private InGameMission[] missions;
        public IReadOnlyList<InGameMission> Missions => missions;


        private int ticketGatheredCount;
        public int TicketGatheredCount => ticketGatheredCount;

        public InGameEnterInfo EnterInfo { get; private set; }

        public HintStatus HintStatus { get; private set; }

        public bool IsGamePaused { get; set; }

        private float limitTime;
        public float LimitTime => limitTime;

        private float playTime;
        public float PlayTime => playTime;
        private bool freezeTimer;

        private DisposableBag disposableBag;
        public ref DisposableBag DisposableBag => ref disposableBag;

        public int RetryCount { get; set; } = 0;

        private Dictionary<AssetType, int> itemUseCountDict = new Dictionary<AssetType, int>
        {
            { AssetType.InGameItem1, 0 },
            { AssetType.InGameItem2, 0 },
            { AssetType.InGameItem3, 0 },
            { AssetType.InGameItem4, 0 }
        };
    }
}
