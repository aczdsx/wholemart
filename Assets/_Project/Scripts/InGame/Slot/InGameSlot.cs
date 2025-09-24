using UnityEngine;
using WholeMart.InGame;
using WholeMart.InGame.Prop;

public class InGameSlot : MonoBehaviour
{
    [SerializeField] private Animator slotAnimator;
    [SerializeField] private Transform targetTr;
    [SerializeField] private Transform propRootTr;
    [SerializeField] private GameObject shadow;
    [SerializeField] private ParticleSystem arrivalEffect;

    // for last slot
    [SerializeField] private Animator warningAnimator;

    public Transform TargetTransform => targetTr;
    public Transform PropRootTransform => propRootTr;

    private InGameContext inGameContext;
    private PropBase attachedProp;

    private void Awake()
    {
        targetTr.position = propRootTr.position;
    }

    public void SetInGameContext(InGameContext context)
    {
        inGameContext = context;
    }

    public void PlayArrivalAnimation()
    {
        slotAnimator.Play("Block_Pick", 0, 0f);
        arrivalEffect.Play();
        // slotAnimator.Play("Block_Pick_01");
    }

    public void PlayWeakArrivalAnimation()
    {
        slotAnimator.Play("Block_Pick_Simple", 0, 0f);
        // slotAnimator.Play("Block_Pick_01");
    }

    public void PlayIdleAnimation()
    {
        slotAnimator.Play("Block_Pick_Idle", 0, 0f);
    }

    public void PlayWarningAnimation(bool isWarn)
    {
        if (isWarn)
            warningAnimator.Play("Loop");
        else
            warningAnimator.Play("Idle");
    }

    public void PlayMergeAnimation()
    {
        slotAnimator.Play("Block_Pick_Match", 0, 0f);
    }

    private void Update()
    {
        shadow.SetActive(propRootTr.childCount > 0);
    }
}

