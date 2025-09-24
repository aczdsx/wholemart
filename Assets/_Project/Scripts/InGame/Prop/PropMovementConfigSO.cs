using UnityEngine;

[CreateAssetMenu(fileName = "PropMovementConfig", menuName = "WholeMart/Prop Movement Config", order = 1)]
public class PropMovementConfigSO : ScriptableObject
{
    [Header("비행 시간")]
    public float Duration = 0.4f;

    [Header("가속도 곡선")]
    public AnimationCurve PathCurve = AnimationCurve.Linear(0, 0, 1, 1);

    [Header("베지어 곡선 제어점(시작-끝 사이 비율)")]
    [Range(0f, 1f)] public float ControlPoint1Min = 0.2f;
    [Range(0f, 1f)] public float ControlPoint1Max = 0.4f;
    [Range(0f, 1f)] public float ControlPoint2Min = 0.6f;
    [Range(0f, 1f)] public float ControlPoint2Max = 0.8f;

    [Header("곡선 경로의 랜덤 범위")]
    public Vector3 CurveRangeMin = new(1f, 1f, 3f);
    public Vector3 CurveRangeMax = new(3f, 3f, 7f);

    [Header("총 회전량 (degrees)")]
    public Vector3 TotalRotationAmount = new(360, 540, 360);

    [Header("회전이 완료되는 시점 (0~1)")]
    [Range(0f, 1f)] public float RotationFinishRatio = 0.5f;

    [Header("스케일 애니메이션 설정")]
    [Tooltip("시작 스케일 값")]
    public float StartScale = 1f;

    [Tooltip("중간에 도달할 최대 스케일 값")]
    public float PeakScale = 1.3f;

    [Tooltip("최종적으로 도달할 스케일 값")]
    public float EndScale = 1f;

    [Tooltip("스케일 변화 곡선 (0~1)")]
    public AnimationCurve ScaleCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
}

