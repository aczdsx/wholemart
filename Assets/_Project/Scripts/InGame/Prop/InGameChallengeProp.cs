using System;
using Cysharp.Threading.Tasks;
using R3;
using RabbitDog.Utility;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Random = UnityEngine.Random;

namespace WholeMart.InGame.Prop
{
    public class InGameChallengeProp : SelectableProp
    {
        private enum State
        {
            Idle,
            Moving,
            Captured
        }

        [Header("Fly Configuration")]
        [SerializeField] private AssetReferenceT<PropMovementConfigSO> movement;

        [SerializeField] private Vector3 captureRotation = new Vector3(-30f, 0f, 15f);
        [SerializeField] private Vector3 captureScale = Vector3.one;

        public Vector3 CaptureRotation => captureRotation;
        public Vector3 CaptureScale => captureScale;

        private PropMovementConfigSO MovementConfig => movement.Asset as PropMovementConfigSO;

        public override string ListenerName => name;
        private State CurrentState { get; set; }
        public bool IsIdle => CurrentState == State.Idle;

        public override int TouchPriority => 0;
        protected override bool IsTouchable => IsIdle;

        private Observable<Unit> dd;

        public override void Awake()
        {
            base.Awake();
            movement.LoadAssetAsync();
            //SoundManager.PlaySFX("sfx_ingame_ticket_position");
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            movement.ReleaseAsset();
        }

        protected override void OnClick()
        {
            base.OnClick();
            SoundManager.PlaySFX("sfx_ingame_ticket_click");
            TriggerFlyAsync().Forget();
        }

        #region Movement
        private async Awaitable TriggerFlyAsync()
        {
            Vector3 GetShortestDelta(Vector3 from, Vector3 to)
            {
                return new Vector3(Delta(from.x, to.x), Delta(from.y, to.y), Delta(from.z, to.z));
                float Delta(float f, float t)
                {
                    float d = Mathf.Repeat(t - f, 360f);
                    return d > 180f ? d - 360f : d;
                }
            }

            Vector3 GetCubicBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
            {
                float u = 1 - t;
                return u * u * u * p0
                       + 3f * u * u * t * p1
                       + 3f * u * t * t * p2
                       + t * t * t * p3;
            }

            if (CurrentState == State.Moving)
                return;

            CurrentState = State.Moving;

            // Record start
            var startPos = transform.position;
            var startScale = transform.localScale;
            var startRotEuler = transform.rotation.eulerAngles;

            // ─── 좌/우 방향에 따라 Y축 회전 방향 결정 ───
            float horizontalSign = startPos.x > _context.FakeTicketNode.transform.position.x ? -1f : 1f;
            Vector3 adjustedTotalRot = new Vector3(
                MovementConfig.TotalRotationAmount.x,
                MovementConfig.TotalRotationAmount.y * horizontalSign,
                MovementConfig.TotalRotationAmount.z
            );
            var deltaRot = adjustedTotalRot + GetShortestDelta(startRotEuler, Vector3.zero);
            // ─────────────────────────────────────────

            // — Control Point 계산 —
            float r1 = Random.Range(MovementConfig.ControlPoint1Min, MovementConfig.ControlPoint1Max);
            float r2 = Random.Range(MovementConfig.ControlPoint2Min, MovementConfig.ControlPoint2Max);
            if (r1 > r2) (r1, r2) = (r2, r1);

            int signX = Random.value > 0.5f ? 1 : -1;
            Vector3 randomOffset = new Vector3(
                Random.Range(MovementConfig.CurveRangeMin.x, MovementConfig.CurveRangeMax.x) * signX,
                Random.Range(MovementConfig.CurveRangeMin.y, MovementConfig.CurveRangeMax.y),
                Random.Range(MovementConfig.CurveRangeMin.z, MovementConfig.CurveRangeMax.z)
            );

            var control1 = Vector3.Lerp(startPos, _context.FakeTicketNode.transform.position, r1) + randomOffset;
            var control2 = Vector3.Lerp(startPos, _context.FakeTicketNode.transform.position, r2) + randomOffset;
            // ————————————————

            var timer = 0f;

            while (timer < MovementConfig.Duration)
            {
                timer += Time.deltaTime;
                float rawT = Mathf.Clamp01(timer / MovementConfig.Duration);
                float t = MovementConfig.PathCurve.Evaluate(rawT);

                // Position (Cubic Bezier)
                Vector3 pos = GetCubicBezierPoint(t, startPos, control1, control2, _context.FakeTicketNode.transform.position);
                transform.position = pos;

                // Rotation
                float rotT = Mathf.Clamp01(rawT / MovementConfig.RotationFinishRatio);
                Vector3 rotEuler = startRotEuler + deltaRot * rotT;
                transform.rotation = Quaternion.Euler(rotEuler);

                // Scale: startScale → peak → endScale
                float scaleRawT = rawT;
                if (scaleRawT < 0.5f)
                {
                    float phase = scaleRawT / 0.5f;
                    float curve = MovementConfig.ScaleCurve.Evaluate(phase);
                    float factor = Mathf.Lerp(MovementConfig.StartScale, MovementConfig.PeakScale, curve);
                    transform.localScale = startScale * factor;
                }
                else
                {
                    float phase = (scaleRawT - 0.5f) / 0.5f;
                    float curve = MovementConfig.ScaleCurve.Evaluate(phase);
                    float factor = Mathf.Lerp(MovementConfig.PeakScale, MovementConfig.EndScale, curve);
                    transform.localScale = startScale * factor;
                }

                await Awaitable.NextFrameAsync();
            }

            SoundManager.PlaySFX("sfx_ingame_ticket_get");

            // Finish
            CurrentState = State.Captured;
            _context.AddTicketGatheredCount();
            gameObject.SetActive(false);
        }
        #endregion
    }
}
