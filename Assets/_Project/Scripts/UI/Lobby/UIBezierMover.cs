using RabbitDog;
using UnityEngine;

public class UIBezierMover : CachedMonoBehaviour
{
    [Header("UI Bezier Movement")]
    public Vector3 startPoint;
    public Vector3 endPoint;

    [Header("Bezier Curve Controls")]
    [Range(0f, 1f)]
    public float controlPointOffsetRatio = 0.5f;
    [Tooltip("Minimum and maximum offset values (can span negative to positive). Only values outside the dead zone will be applied.")]
    public Vector2 controlPointOffsetMin = new Vector2(-5f, -5f);
    public Vector2 controlPointOffsetMax = new Vector2(5f, 5f);
    public Vector2 controlPointDeadZone = new Vector2(1f, 1f);

    [Header("Scale Over Time")]
    [Tooltip("Local scale at the start of the movement.")]
    public Vector3 startScale = Vector3.one;
    [Tooltip("Local scale at the end of the movement.")]
    public Vector3 endScale = Vector3.one;

    [Header("Arrival Effect Prefab (UI)")]
    [Tooltip("UI prefab (with RectTransform) that will be instantiated/preloaded under the same parent Canvas at the end point.")]
    public GameObject arrivalEffectPrefab;

    [Header("Animation Settings")]
    public float duration = 1f;
    public AnimationCurve curve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    
    private RectTransform rectTransform;
    private bool isMoving;
    private float elapsedTime;
    private Vector2 controlPoint;
    private GameObject pooledEffect;
    
    public bool IsMoving => isMoving;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        // Preload arrival effect
        if (arrivalEffectPrefab != null && rectTransform.parent != null)
        {
            pooledEffect = Instantiate(arrivalEffectPrefab, rectTransform.parent);
            pooledEffect.SetActive(false);
        }

        // Warm-up methods to reduce first-frame spikes
        _ = Vector2.Lerp(Vector2.zero, Vector2.one, 0.5f);
        _ = CalculateBezierPoint(0.5f, Vector2.zero, Vector2.one * 0.5f, Vector2.one);
        _ = curve.Evaluate(0.5f) * Vector2.one;
    }
    
    void Update()
    {
        if (isMoving)
            MoveAlongBezier();
    }

    /// <summary>
    /// Starts the bezier movement and scale tween on this UI element.
    /// </summary>
    public void StartMovement()
    {
        elapsedTime = 0f;
        rectTransform.position = startPoint;
        rectTransform.localScale = startScale;

        Vector2 midPoint = Vector2.Lerp(startPoint, endPoint, controlPointOffsetRatio);
        float offsetX = GenerateOffset(controlPointOffsetMin.x, controlPointOffsetMax.x, controlPointDeadZone.x);
        float offsetY = GenerateOffset(controlPointOffsetMin.y, controlPointOffsetMax.y, controlPointDeadZone.y);
        controlPoint = midPoint + new Vector2(offsetX, offsetY);
        isMoving = true;
        SoundManager.PlaySFX("sfx_stage_clear_gold_start");
    }

    void MoveAlongBezier()
    {
        elapsedTime += Time.deltaTime;
        float t = Mathf.Clamp01(elapsedTime / duration);
        float ct = curve.Evaluate(t);

        // Update position and scale
        rectTransform.position = CalculateBezierPoint(ct, startPoint, controlPoint, endPoint);
        rectTransform.localScale = Vector3.Lerp(startScale, endScale, t);

        if (t >= 1f)
        {
            // Activate pooled effect at end point
            if (pooledEffect != null)
            {
                RectTransform effRt = pooledEffect.GetComponent<RectTransform>();
                if (effRt != null)
                    effRt.position = endPoint;
                pooledEffect.SetActive(true);
            }
            isMoving = false;
            gameObject.SetActive(false);
            SoundManager.PlaySFX("sfx_stage_clear_gold_end");
            Destroy(gameObject, 1.5f);
        }
    }

    float GenerateOffset(float min, float max, float deadZone)
    {
        float val;
        do { val = Random.Range(min, max); }
        while (Mathf.Abs(val) < deadZone);
        return val;
    }

    Vector2 CalculateBezierPoint(float t, Vector2 p0, Vector2 p1, Vector2 p2)
    {
        float u = 1f - t;
        return u * u * p0 + 2f * u * t * p1 + t * t * p2;
    }
}
