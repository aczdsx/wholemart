using System;
using RabbitDog.Utility;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using WholeMart.Common;
using Random = UnityEngine.Random;

namespace WholeMart.InGame.Effect
{
    public class UIEffectMoverFromWorld : MonoBehaviour
    {
        [Header("World → UI 설정")]
        public Vector3 startWorldPoint;
        public RectTransform uiEffect;
        public RectTransform targetUI;
        public Canvas canvas;

        [Header("이동 설정")]
        public float moveDuration = 0.5f;
        public AnimationCurve moveCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

        [Header("X축 Bézier 컨트롤 범위 (Relative)")]
        [Tooltip("시작점 기준 상대 X 오프셋의 최소/최대값 (음수/양수) 예: -100~100")]
        public Vector2 bezierControlPointXRange = new Vector2(-100f, 100f);

        [Header("도착 효과")]
        public AssetReferenceT<GameObject> hitEffectPrefab;

        // ▼▼▼ [추가] 시작 효과 (인스펙터에서 일반 프리팹 끼워넣기) ▼▼▼
        [Header("출발 효과(현재 위치에서 즉시 생성)")]
        [Tooltip("Launch 시작 시 현재 위치에서 생성할 일반 프리팹")]
        public GameObject startEffectPrefab;

        [Tooltip("true면 월드 공간 startWorldPoint에서, false면 UI(Canvas) 공간 anchoredPosition에서 생성")]
        public bool startEffectUseWorldSpace = false;

        [Tooltip("생성 후 자동 파괴 시간(초). 0 이하이면 파괴하지 않음")]
        public float startEffectLifetime = 2f;
        // ▲▲▲ [추가] 끝 ▲▲▲

        private Action<UIEffectMoverFromWorld> onComplete;

        public void SetData(Vector3 startWorldPoint, RectTransform targetUI, Canvas canvas, Action<UIEffectMoverFromWorld> onComplete)
        {
            this.startWorldPoint = startWorldPoint;
            this.targetUI = targetUI;
            this.canvas = canvas;
            this.onComplete = onComplete;
        }

        public async Awaitable Launch()
        {
            // 월드 위치를 스크린 좌표로 변환 후 캔버스 로컬 포인트로 변환
            Vector2 screenPos = InGameManager.MainCamera.WorldToScreenPoint(startWorldPoint);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvas.transform as RectTransform,
                screenPos,
                null,
                out Vector2 anchoredPos
            );

            uiEffect.anchoredPosition = anchoredPos;
            uiEffect.gameObject.SetActive(true);
            gameObject.SetActive(true);

            // ▼▼▼ [추가] 시작 이펙트 생성 ▼▼▼
            SpawnStartEffect(anchoredPos);
            // ▲▲▲ [추가] 끝 ▲▲▲

            await MoveUIEffect();
        }

        private async Awaitable MoveUIEffect()
        {
            AsyncOperationHandle<GameObject> handle = hitEffectPrefab.InstantiateAsync(targetUI.position, Quaternion.identity, canvas.transform);
            handle.Completed += op =>
            {
                op.Result.SetActive(false);
            };

            Vector2 startPos = uiEffect.anchoredPosition;

            // targetUI 위치를 캔버스 로컬 좌표로 변환
            Vector2 targetScreenPos = RectTransformUtility.WorldToScreenPoint(null, targetUI.position);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvas.transform as RectTransform,
                targetScreenPos,
                null,
                out Vector2 targetPos
            );

            float elapsed = 0f;
            // X축 컨트롤 포인트 오프셋을 랜덤 선택
            float cpX = Random.Range(bezierControlPointXRange.x, bezierControlPointXRange.y);

            while (elapsed < moveDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / moveDuration);
                float curved = moveCurve.Evaluate(t);

                // X축은 Quadratic Bézier, Y축은 moveCurve에 따른 선형 보간
                float x = QuadraticBezier(
                    startPos.x,
                    startPos.x + cpX,
                    targetPos.x,
                    t
                );
                float y = Mathf.Lerp(startPos.y, targetPos.y, curved);

                uiEffect.anchoredPosition = new Vector2(x, y);
                await Awaitable.NextFrameAsync();
            }

            // 최종 위치 보정
            uiEffect.anchoredPosition = targetPos;
            EndMove(handle).Forget();
        }

        private async Awaitable EndMove(AsyncOperationHandle<GameObject> handle)
        {

            await Awaitable.WaitForSecondsAsync(0.1f);
            if (handle.IsValid())
            {
                handle.Result.SetActive(true);
                await Awaitable.WaitForSecondsAsync(1.5f);
                Destroy(handle.Result);
                handle.Release();
            }

            if (onComplete != null)
            {
                uiEffect.gameObject.SetActive(false);
                onComplete?.Invoke(this);
            }
        }

        /// <summary>
        /// t에 따른 1D Quadratic Bézier 계산 (p0→p2, p1은 중간 제어점)
        /// </summary>
        private float QuadraticBezier(float p0, float p1, float p2, float t)
        {
            float u = 1 - t;
            return u * u * p0 + 2 * u * t * p1 + t * t * p2;
        }

        // ▼▼▼ [추가] 시작 이펙트 생성 헬퍼 ▼▼▼
        private void SpawnStartEffect(Vector2 anchoredPos)
        {
            if (startEffectPrefab == null || canvas == null) return;

            if (startEffectUseWorldSpace)
            {
                // 월드 공간: startWorldPoint에서 생성
                var go = Instantiate(startEffectPrefab, startWorldPoint, Quaternion.identity);
                if (startEffectLifetime > 0f) Destroy(go, startEffectLifetime);
            }
            else
            {
                // UI(Canvas) 공간: 캔버스 하위로 생성 후 anchoredPosition 배치
                var go = Instantiate(startEffectPrefab, canvas.transform);
                var rt = go.transform as RectTransform;

                if (rt != null)
                {
                    rt.anchorMin = new Vector2(0.5f, 0.5f);
                    rt.anchorMax = new Vector2(0.5f, 0.5f);
                    rt.pivot = new Vector2(0.5f, 0.5f);
                    rt.anchoredPosition = anchoredPos;
                    rt.localScale = Vector3.one;
                }
                else
                {
                    // RectTransform이 없는 경우, 로컬포인트를 월드포인트로 변환해 위치 지정
                    var canvasRect = canvas.transform as RectTransform;
                    Vector3 world = canvasRect.TransformPoint(anchoredPos);
                    go.transform.position = world;
                }

                if (startEffectLifetime > 0f) Destroy(go, startEffectLifetime);
            }
        }
        // ▲▲▲ [추가] 끝 ▲▲▲
    }
}
