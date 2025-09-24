using System.Threading;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using WholeMart.InGame.Prop;

namespace WholeMart.InGame.Effects
{
    [RequireComponent(typeof(Transform))]
    public class RocketCurveMover : MonoBehaviour
    {
        [Header("Target")]
        [Tooltip("도달할 목표 Transform")]
        [SerializeField] private InGameNormalProp target;

        [Header("Curve Settings")]
        [Tooltip("비행 시간(초)")]
        [SerializeField] private float flightDuration = 1.2f;
        [Tooltip("커브 반경 최소값")]
        [SerializeField] private float minCurveRadius = 0.5f;
        [Tooltip("커브 반경 최대값")]
        [SerializeField] private float maxCurveRadius = 3f;
        [Tooltip("이징 커브 (Linear 추천)")]
        [SerializeField] private AnimationCurve pathCurve = AnimationCurve.Linear(0, 0, 1, 1);

        [Header("Ellipse Settings")]
        [Tooltip("X축 반경 비율 (1=원형)")]
        [Range(0.2f, 2f)]
        [SerializeField] private float ellipseRatioX = 1f;
        [Tooltip("Z축 반경 비율 (1=원형)")]
        [Range(0.2f, 2f)]
        [SerializeField] private float ellipseRatioZ = 1f;

        [Header("Height Arc")]
        [Tooltip("출발점과 도착점을 잇는 동안 최고점으로 솟구칠 높이 (유닛)")]
        [SerializeField] private float heightOffset = 2f;

        [Header("Effects")]
        [SerializeField] private AssetReferenceGameObject startEffectPrefab;
        [SerializeField] private AssetReferenceGameObject trailParticlePrefab;
        [SerializeField] private AssetReferenceGameObject explosionEffectPrefab;
        [SerializeField] private float explosionEffectLifetime = 2f;

        [Header("Rotation Smoothing")]
        [SerializeField] private float rotationSpeed = 10f;

        // 내부 캐시
        Transform _t;
        Vector3 _center;
        float _startAngle, _deltaAngle, _radius;
        float _startY, _endY;
        AsyncOperationHandle<GameObject> _startEffectHandle;
        AsyncOperationHandle<GameObject> _trailEffectHandle;
        AsyncOperationHandle<GameObject> _explosionEffectHandle;

        private void Awake()
        {
            _t = transform;
            if (startEffectPrefab.RuntimeKeyIsValid())
            {
                _startEffectHandle = startEffectPrefab.InstantiateAsync();
                _startEffectHandle.Completed += op => op.Result.SetActive(false);
            }
            if (trailParticlePrefab.RuntimeKeyIsValid())
            {
                _trailEffectHandle = trailParticlePrefab.InstantiateAsync();
                _trailEffectHandle.Completed += op => op.Result.SetActive(false);
            }
            if (explosionEffectPrefab.RuntimeKeyIsValid())
            {
                _explosionEffectHandle = explosionEffectPrefab.InstantiateAsync();
                _explosionEffectHandle.Completed += op => op.Result.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            if (_startEffectHandle.IsValid()) Addressables.Release(_startEffectHandle);
            if (_trailEffectHandle.IsValid()) Addressables.Release(_trailEffectHandle);
            if (_explosionEffectHandle.IsValid()) Addressables.Release(_explosionEffectHandle);
        }

        public void SetTarget(InGameNormalProp newTarget)
        {
            target = newTarget;
            target.TargetedByItem();
        }

        public async Awaitable Launch()
        {
            if (target == null) return;

            // 출발 이펙트
            if (startEffectPrefab.RuntimeKeyIsValid())
            {
                _startEffectHandle.Result.transform.position = _t.position;
                _startEffectHandle.Result.transform.rotation = _t.rotation;
                _startEffectHandle.Result.SetActive(true);
            }

            // 높이 정보
            _startY = _t.position.y;
            _endY = target.TargetableTransform.position.y;

            ComputeCircleParameters();
            AlignInitialRotation();

            // 트레일 파티클 붙이기
            if (trailParticlePrefab.RuntimeKeyIsValid())
            {
                _trailEffectHandle.Result.transform.SetParent(_t);
                _trailEffectHandle.Result.transform.localPosition = Vector3.zero;
                _trailEffectHandle.Result.transform.localRotation = Quaternion.identity;
                _trailEffectHandle.Result.SetActive(true);
            }

            SoundManager.PlaySFX("sfx_ingame_item_rocket_1");
            // // 트레일 detach & destroy
            // var trail = _t.GetComponentInChildren<ParticleSystem>();
            // if (trail != null && trail.transform.parent == _t)
            // {
            //     trail.transform.parent = null;
            //     Destroy(trail.gameObject, trailLifetimeAfterArrival);
            // }

            Vector3 lastPos = _t.position;
            float elapsed = 0f;

            while (elapsed < flightDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / flightDuration);
                float curveT = pathCurve.Evaluate(t);
                float ang = _startAngle + _deltaAngle * curveT;

                // 타원 궤적 (X/Z)
                Vector3 offset = new Vector3(
                    Mathf.Cos(ang) * _radius * ellipseRatioX,
                    0f,
                    Mathf.Sin(ang) * _radius * ellipseRatioZ
                );
                Vector3 next = _center + offset;

                // Y 아크: 선형 보간 + 포물선 최고점
                float heightArc = Mathf.Sin(Mathf.PI * curveT) * heightOffset;
                next.y = Mathf.Lerp(_startY, _endY, curveT) + heightArc;

                _t.position = next;

                // 헤드 회전
                Vector3 vel = (next - lastPos) / Time.deltaTime;
                if (vel.sqrMagnitude > 0.001f)
                {
                    var want = Quaternion.LookRotation(vel.normalized, Vector3.up);
                    _t.rotation = Quaternion.Slerp(_t.rotation, want, rotationSpeed * Time.deltaTime);
                }

                lastPos = next;
                await Awaitable.NextFrameAsync();
                if (target == null)
                    return;
            }

            // 도착 스냅 (정확히 target 위치)
            _t.position = target.TargetableTransform.position;

            // 폭발 이펙트
            if (explosionEffectPrefab.RuntimeKeyIsValid())
            {
                _explosionEffectHandle.Result.transform.position = target.TargetableTransform.position;
                _explosionEffectHandle.Result.transform.rotation = Quaternion.identity;
                _explosionEffectHandle.Result.SetActive(true);
                SoundManager.PlaySFX("sfx_ingame_item_rocket_2");
            }

            target.RemoveFromItem();

            // 트레일 파티클 때기
            if (trailParticlePrefab.RuntimeKeyIsValid())
            {
                _trailEffectHandle.Result.transform.SetParent(null);
            }

            gameObject.SetActive(false);
            // 폭발 이펙트 연출 시간동안 기다리기
            await Awaitable.WaitForSecondsAsync(explosionEffectLifetime);
        }

        private void ComputeCircleParameters()
        {
            Vector3 p0 = transform.position;
            Vector3 p1 = target.TargetableTransform.position;
            p0.y = p1.y = 0; // 수평 XZ 계산만

            float chord = Vector3.Distance(p0, p1);
            float dynMax = Mathf.Min(maxCurveRadius, chord * 0.5f);
            float rangeMax = Mathf.Max(minCurveRadius, dynMax);

            bool cw = Random.value < 0.5f;
            float pick = Random.Range(minCurveRadius, rangeMax);
            _radius = Mathf.Max(pick, chord * 0.5f + 0.001f);

            Vector3 mid = (p0 + p1) * 0.5f;
            Vector3 dir = (p1 - p0).normalized;
            Vector3 perp = Vector3.Cross(dir, Vector3.up).normalized;
            _center = mid + perp * Mathf.Sqrt(_radius * _radius - (chord * chord) * 0.25f);

            Vector3 a0 = p0 - _center;
            Vector3 a1 = p1 - _center;
            _startAngle = Mathf.Atan2(a0.z, a0.x);
            float end = Mathf.Atan2(a1.z, a1.x);

            float delta = end - _startAngle;
            if (delta > Mathf.PI) delta -= 2f * Mathf.PI;
            else if (delta < -Mathf.PI) delta += 2f * Mathf.PI;
            _deltaAngle = cw ? -delta : delta;
        }

        private void AlignInitialRotation()
        {
            float ang0 = _startAngle;
            Vector3 offset = new Vector3(
                Mathf.Cos(ang0) * _radius * ellipseRatioX,
                0f,
                Mathf.Sin(ang0) * _radius * ellipseRatioZ
            );
            Vector3 next = _center + offset;
            next.y = _startY;
            Vector3 dir = (next - _t.position).normalized;
            if (dir.sqrMagnitude > 0.001f)
                _t.rotation = Quaternion.LookRotation(dir, Vector3.up);
        }

    #if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (target == null) return;
            Vector3 p0 = transform.position; Vector3 p1 = target.TargetableTransform.position;
            p0.y = p1.y = 0;
            float chord = Vector3.Distance(p0, p1);
            Vector3 mid = (p0 + p1) * 0.5f;
            Vector3 perp = Vector3.Cross((p1 - p0).normalized, Vector3.up).normalized;

            // 최소 타원 (녹색)
            float rMin = Mathf.Max(minCurveRadius, 0.001f);
            Vector3 cMin = mid + perp * Mathf.Sqrt(rMin * rMin - (chord * chord) * 0.25f);
            Gizmos.color = Color.green;
            DrawEllipse(cMin, rMin);

            // 최대 타원 (빨강)
            float dynMax = Mathf.Min(maxCurveRadius, chord * 0.5f);
            float rMax = Mathf.Max(minCurveRadius, dynMax);
            Vector3 cMax = mid + perp * Mathf.Sqrt(rMax * rMax - (chord * chord) * 0.25f);
            Gizmos.color = Color.red;
            DrawEllipse(cMax, rMax);
        }

        private void DrawEllipse(Vector3 center, float radius)
        {
            int seg = 36;
            Vector3 prev = center + new Vector3(Mathf.Cos(0f) * radius * ellipseRatioX, 0f, Mathf.Sin(0f) * radius * ellipseRatioZ);
            for (int i = 1; i <= seg; i++)
            {
                float theta = i * Mathf.PI * 2f / seg;
                Vector3 next = center + new Vector3(Mathf.Cos(theta) * radius * ellipseRatioX, 0f, Mathf.Sin(theta) * radius * ellipseRatioZ);
                Gizmos.DrawLine(prev, next);
                prev = next;
            }
        }
    #endif
    }
}
