using MemoryPack;
using WholeMart.InGame.Prop;

namespace WholeMart.InGame
{
    [MemoryPackable]
    public sealed partial class InGameSnapshot
    {
        public int stageId;
        public string version;
        public int retryCount;
        public float limitTime;
        public float playTime;
        public int ticketCount;
        public bool isInfHeart;
        public ChallengeSnap challenge; // CurrentChallengeInfo snapshot
        public MissionSnap[] missions;
        public PropSnap[] props;
        public PropType[] specials;
    }

    [MemoryPackable]
    public partial struct PropSnap
    {
        public PropType type;
        public int slotIndex; // from InGameNormalProp.SlotIndex (-1: not in slot, >=0: slot index)
        public InGameNormalProp.State state;
    }

    [MemoryPackable]
    public partial struct MissionSnap
    {
        public int MissionIndex;
        public PropType PropType;
        public int MissionCount;
        public int CurrentCount;
    }

    // Use existing InGameNormalProp.State enum for prop state

    [MemoryPackable]
    public partial struct ChallengeSnap
    {
        public int ChallengeId;
        public PropType PropType;
        public int PropCount;
    }
}
