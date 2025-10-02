using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using CookApps.Inspector;

[RequireComponent(typeof(RectTransform))]
public class UIFlyToTargetCurved : MonoBehaviour
{
    [Header("▶ Target")]
    [SerializeField] private RectTransform target;

    [Header("▶ Flight Duration")]
    [SerializeField] private float duration = 0.5f;

    [Header("▶ Final Scale")]
    [SerializeField] private Vector3 finalScale = Vector3.one;

    [Header("▶ Scale Curve")]
    [SerializeField] private AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("▶ Movement Curve X")]
    [SerializeField] private AnimationCurve curveX = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("▶ Movement Curve Y")]
    [SerializeField] private AnimationCurve curveY = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("▶ Arrival Effect")]
    [SerializeField] private GameObject arrivalEffectPrefab;

    [Header("▶ Destroy Delay")]
    [SerializeField] private float destroyDelay = 1f;

    [Header("▶ Auto Destroy")]
    [SerializeField] private bool autoDestroy = true;

    [Header("▶ Repeat Key")]
    [SerializeField, ReadOnly] private KeyCode repeatKey = KeyCode.L;

    private RectTransform rectT;
    private Canvas parentCanvas;
    private Vector2 startPos, targetPos;
    private bool isFlying;
    private Image imageComp;
    
    public bool IsFlying => isFlying;
    
    public float Duration => duration;

    private void Awake()
    {
        rectT = GetComponent<RectTransform>();
        parentCanvas = rectT.GetComponentInParent<Canvas>();
        imageComp = GetComponent<Image>();
        // 더 이상 Awake 에서 startPos 를 미리 저장하지 않습니다.
    }

#if UNITY_EDITOR
    private void Update()
    {
        if (UnityEngine.InputSystem.Keyboard.current == null)
            return;
                
        if (UnityEngine.InputSystem.Keyboard.current.lKey.wasPressedThisFrame)
            Launch();
    }
#endif
    
    public void SetTarget(RectTransform newTarget)
    {
        target = newTarget;
    }

    public void Launch()
    {
        if (isFlying || target == null) return;
        isFlying = true;

        // ▶ 동적으로 출발점 갱신
        startPos = rectT.anchoredPosition;
        rectT.localScale = Vector3.zero;
        if (imageComp != null) imageComp.enabled = true;

        // ▶ 목표 지점(center) 계산 (기존 로직 그대로)
        var corners = new Vector3[4];
        target.GetWorldCorners(corners);
        Vector3 worldCenter = (corners[0] + corners[2]) * 0.5f;

        Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(
            parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : parentCanvas.worldCamera,
            worldCenter
        );
        RectTransform parentRect = rectT.parent as RectTransform;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect,
            screenPoint,
            parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : parentCanvas.worldCamera,
            out targetPos
        );

        StartCoroutine(FlyRoutine());
    }

    private IEnumerator FlyRoutine()
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            // 위치 보간 (출발점 → targetPos)
            rectT.anchoredPosition = new Vector2(
                Mathf.Lerp(startPos.x, targetPos.x, curveX.Evaluate(t)),
                Mathf.Lerp(startPos.y, targetPos.y, curveY.Evaluate(t))
            );

            // 스케일 보간
            rectT.localScale = finalScale * scaleCurve.Evaluate(t);

            yield return null;
        }

        // 최종 보정
        rectT.anchoredPosition = targetPos;
        rectT.localScale = finalScale;

        // Image 비활성화
        if (imageComp != null) imageComp.enabled = false;

        // 이펙트 생성
        if (arrivalEffectPrefab != null)
        {
            var effect = Instantiate(arrivalEffectPrefab, rectT.parent);
            if (effect.TryGetComponent<RectTransform>(out var rt))
                rt.anchoredPosition = targetPos;
            else
                effect.transform.position = rectT.TransformPoint(targetPos);
        }

        // 자동 파괴
        if (autoDestroy)
            Destroy(gameObject, destroyDelay);

        isFlying = false;
    }
}
