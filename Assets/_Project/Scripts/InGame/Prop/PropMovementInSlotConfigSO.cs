using UnityEngine;

[CreateAssetMenu(fileName = "PropMovementInSlotConfig", menuName = "WholeMart/Prop Movement In Slot Config", order = 1)]
public class PropMovementInSlotConfigSO : ScriptableObject
{
    [Header("Slot Move Settings")]
    [SerializeField] public AnimationCurve MoveCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [SerializeField] public float JumpHeight = 30f;
    [SerializeField] public float SlotMoveDelay = 0.05f;
    [SerializeField] public float SlotMoveDuration = 0.25f;
}

