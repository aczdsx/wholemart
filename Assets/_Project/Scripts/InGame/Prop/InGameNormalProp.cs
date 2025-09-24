using System.Buffers;
using System.Threading;
using PrimeTween;
using RabbitDog.Utility;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Rendering;
using WholeMart.Common;

namespace WholeMart.InGame.Prop
{
    public class InGameNormalProp : SelectableProp
    {
        public enum State
        {
            Idle,
            Targeted,
            Moving,
            Slotted,
            Destroyed
        }

        private static float delay = 0f;

        [Header("Fly Configuration")]
        [SerializeField] private AssetReferenceT<PropMovementConfigSO> movement;
        [SerializeField] private AssetReferenceT<PropMovementInSlotConfigSO> movementInSlot;

        [Header("도착 시 회전 및 크기")]
        [SerializeField] private Vector3 targetRotation = new Vector3(-30f, 0f, 15f);
        [SerializeField] private float targetScale;

        public bool IsLoadedMovementAssets => movement.IsDone && movementInSlot.IsDone;
        private PropMovementConfigSO MovementConfig => movement.Asset as PropMovementConfigSO;
        private PropMovementInSlotConfigSO MovementInSlotConfig => movementInSlot.Asset as PropMovementInSlotConfigSO;

        public Vector3 TargetRotation => targetRotation;

        public State CurrentState { get; private set; }
        public bool IsDestroyed => CurrentState is State.Destroyed or State.Targeted;
        public bool IsInField => targetSlotIndex == -1 && slotIndex == -1;
        public bool IsIdle => CurrentState == State.Idle;
        public bool IsSlotted => CurrentState == State.Slotted;
        public int SlotIndex => slotIndex;

        public bool IsMissionProp { get; private set; } = false;

        private int targetSlotIndex = -1;
        private int slotIndex = -1;

        private CancellationTokenSource cts = new();

        public override string ListenerName => name;
        public override int TouchPriority => 0;
        protected override bool IsTouchable => IsIdle;

        public override void Awake()
        {
            base.Awake();
            movement.LoadAssetAsync();
            movementInSlot.LoadAssetAsync();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            movement.ReleaseAsset();
            movementInSlot.ReleaseAsset();
            cts.Cancel();
            cts.Dispose();
        }

        protected override void OnClick()
        {
            base.OnClick();
            SoundManager.PlaySFX("sfx_ingame_prop_click");
        }

        public void SetIsMissionProp(InGameMission[] missions)
        {
            foreach (var mission in missions)
            {
                if (mission.PropType == PropType)
                {
                    IsMissionProp = true;
                    break;
                }
            }
        }

        public void MoveToSlot(int slotIndex)
        {
            if (IsDestroyed)
                return;

            targetSlotIndex = slotIndex;
            if (this.slotIndex == targetSlotIndex)
                return;

            if (this.slotIndex == -1)
            {
                DisablePhysics();
                TriggerFlyAsync(targetSlotIndex).Forget();
            }
            else
            {
                MoveWithJumpAsync(targetSlotIndex).Forget();
            }
        }

        public void Merge()
        {
            CancelMovement();
            CurrentState = State.Destroyed;
        }

        public void TargetedByItem()
        {
            CurrentState = State.Targeted;
        }

        public void RemoveFromItem()
        {
            propRigidbody.isKinematic = true;
            propRigidbody.useGravity = false;
            CurrentState = State.Destroyed;
            HapticPatternsHelper.PlayHardHaptic();
            Tween.Scale(scaleTransform, scaleTransformOriginalScale * 2.0f, 0.2f, Ease.InBack).OnComplete(this, self =>
            {
                self.DisablePhysics();
                if (self.IsInField)
                {
                    self._context.DecreaseMissionCount(self.PropType, 1);
                }
                self.gameObject.SetActive(false);
            });
        }

        public virtual void RemoveFromVacuum(Vector3 targetPosition)
        {
            DisablePhysics();
            CurrentState = State.Destroyed;
            transform.Jump(
                    targetPosition,
                    height: 4f,
                    numJumps: 1,
                    duration: 0.5f
                )
                .OnComplete(() =>
                {
                    gameObject.SetActive(false);
                    if (IsInField)
                        _context.DecreaseMissionCount(PropType, 1);
                });

            Tween.Scale(transform, Vector3.zero, 0.2f, Ease.InCirc, startDelay: 0.3f);
        }

        public async Awaitable PopFromSlot(CancellationToken token = default)
        {
            transform.SetParent(_context.StageRoot);
            float maxAngle = 15f;

            float baseElevationAngle = 30f;
            Quaternion elevation = Quaternion.Euler(-baseElevationAngle, 0f, 0f);
            Vector3 baseDirection = elevation * Vector3.forward;

            Quaternion randomRotation = Quaternion.AngleAxis(
                Random.Range(0f, maxAngle),
                Random.onUnitSphere
            );

            Vector3 direction = randomRotation * baseDirection;

            EnablePhysics();
            TemporarilyIgnoreWallCollision().Forget();
            direction = direction.normalized;
            propRigidbody.linearVelocity = (direction * 15f);
            _ = Tween.Scale(transform, originalScale, 0.2f, Ease.InOutCirc);
            float torqueMagnitude = 5f;
            Vector3 randomTorque = new Vector3(
                Random.Range(-1f, 1f),
                Random.Range(-1f, 1f),
                Random.Range(-1f, 1f)
            ).normalized * torqueMagnitude;
            propRigidbody.AddTorque(randomTorque, ForceMode.VelocityChange);
            await Awaitable.WaitForSecondsAsync(0.5f);
            if (token.IsCancellationRequested)
                return;
            propRenderer.shadowCastingMode = ShadowCastingMode.On;
            propRenderer.enabled = true;
            _context.IncreaseMissionCount(propType, 1);
            targetSlotIndex = -1;
            slotIndex = -1;
            CurrentState = State.Idle;
            SetSelectable(true);
        }

        private async Awaitable TemporarilyIgnoreWallCollision()
        {
            // 1. 주변 벽 콜라이더 찾기
            var wallColliders = ArrayPool<Collider>.Shared.Rent(5);
            var count = Physics.OverlapSphereNonAlloc(transform.position, 1f, wallColliders, LayerMask.NameToLayer("Wall"));
            if (count == 0)
                return;

            // 2. 충돌 무시 시작
            for (var i = 0; i < count; i++)
            {
                Physics.IgnoreCollision(propCollider, wallColliders[i], true);
            }

            // 3. 지정된 시간만큼 대기
            await Awaitable.WaitForSecondsAsync(0.25f);

            // 4. 충돌 다시 활성화
            for (var i = 0; i < count; i++)
            {
                Physics.IgnoreCollision(propCollider, wallColliders[i], false);
            }

            // 5. 리턴
            ArrayPool<Collider>.Shared.Return(wallColliders);
        }

        #region Movement
        private async Awaitable TriggerFlyAsync(int targetSlotIndex)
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

            this.targetSlotIndex = targetSlotIndex;
            if (CurrentState == State.Moving)
                return;

            CurrentState = State.Moving;
            var token = cts.Token;

            // Record start
            var startPos = transform.position;
            var startScale = transform.localScale.x;
            var startRotEuler = transform.rotation.eulerAngles;

            // ─── 좌/우 방향에 따라 Y축 회전 방향 결정 ───
            float horizontalSign = startPos.x > _context.SlotController.GetSlot(this.targetSlotIndex).TargetTransform.position.x ? -1f : 1f;
            Vector3 adjustedTotalRot = new Vector3(
                MovementConfig.TotalRotationAmount.x,
                MovementConfig.TotalRotationAmount.y * horizontalSign,
                MovementConfig.TotalRotationAmount.z
            );
            var deltaRot = adjustedTotalRot + GetShortestDelta(startRotEuler, targetRotation);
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

            var control1 = Vector3.Lerp(startPos, _context.SlotController.GetSlot(this.targetSlotIndex).TargetTransform.position, r1) + randomOffset;
            var control2 = Vector3.Lerp(startPos, _context.SlotController.GetSlot(this.targetSlotIndex).TargetTransform.position, r2) + randomOffset;
            // ————————————————

            var timer = 0f;

            while (timer < MovementConfig.Duration)
            {
                timer += Time.deltaTime;
                float rawT = Mathf.Clamp01(timer / MovementConfig.Duration);
                float t = MovementConfig.PathCurve.Evaluate(rawT);

                // Position (Cubic Bezier)
                Vector3 pos = GetCubicBezierPoint(t, startPos, control1, control2, _context.SlotController.GetSlot(this.targetSlotIndex).TargetTransform.position);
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
                    float factor = Mathf.Lerp(MovementConfig.StartScale * startScale, MovementConfig.PeakScale * startScale, curve);
                    transform.localScale = Vector3.one * factor;
                }
                else
                {
                    float phase = (scaleRawT - 0.5f) / 0.5f;
                    float curve = MovementConfig.ScaleCurve.Evaluate(phase);
                    float factor = Mathf.Lerp(MovementConfig.PeakScale * startScale, targetScale, curve);
                    transform.localScale = Vector3.one * factor;
                }

                await Awaitable.NextFrameAsync(token);
                if (token.IsCancellationRequested)
                    return;
            }

            SoundManager.PlaySFX("sfx_ingame_prop_move");

            // Finish
            CurrentState = State.Slotted;

            slotIndex = this.targetSlotIndex;
            var targetSlot = _context.SlotController.GetSlot(slotIndex);
            transform.SetParent(targetSlot.PropRootTransform);
            transform.localPosition = Vector3.zero;
            transform.rotation = Quaternion.Euler(targetRotation);
            targetSlot.PlayArrivalAnimation();
            propRenderer.shadowCastingMode = ShadowCastingMode.Off;
            _context.EventPublisher.PropSlottedSubject?.OnNext((this, true));
        }

        private async Awaitable MoveWithJumpAsync(int targetSlotIndex)
        {
            this.targetSlotIndex = targetSlotIndex;
            if (CurrentState == State.Moving)
                return;

            CurrentState = State.Moving;
            CachedTr.SetParent(_context.StageRoot);
            var token = cts.Token;
            var realDelay = delay;
            delay += MovementInSlotConfig.SlotMoveDelay;
            await Awaitable.WaitForSecondsAsync(realDelay, token);
            if (token.IsCancellationRequested)
                return;

            delay = 0f;

            while (this.targetSlotIndex != slotIndex)
            {
                var startPos = CachedTr.position;
                var nextSlotIndex = slotIndex + (this.targetSlotIndex > slotIndex ? 1 : -1);
                var targetPos = _context.SlotController.GetSlot(nextSlotIndex).TargetTransform.position;
                float elapsed = 0f;
                while (elapsed < MovementInSlotConfig.SlotMoveDuration)
                {
                    elapsed += Time.deltaTime;
                    float t = Mathf.Clamp01(elapsed / MovementInSlotConfig.SlotMoveDuration);
                    float curvedT = MovementInSlotConfig.MoveCurve.Evaluate(t);

                    Vector3 horizontal = Vector3.Lerp(startPos, targetPos, curvedT);
                    float jumpOffset = Mathf.Sin(Mathf.PI * curvedT) * MovementInSlotConfig.JumpHeight;
                    CachedTr.position = new Vector3(horizontal.x, startPos.y, horizontal.z + jumpOffset);

                    await Awaitable.NextFrameAsync(token);
                    if (token.IsCancellationRequested)
                    {
                        return;
                    }
                }

                SoundManager.PlaySFX("sfx_ingame_prop_move");
                _context.SlotController.GetSlot(nextSlotIndex).PlayWeakArrivalAnimation();
                CachedTr.position = targetPos;
                slotIndex = nextSlotIndex;
            }

            CachedTr.SetParent(_context.SlotController.GetSlot(this.targetSlotIndex).PropRootTransform);
            CachedTr.localPosition = Vector3.zero;
            CurrentState = State.Slotted;
            _context.EventPublisher.PropSlottedSubject?.OnNext((this, false));
        }

        public void CancelMovement()
        {
            if (CurrentState != State.Moving)
                return;

            cts.Cancel();
            cts = new CancellationTokenSource();
            CurrentState = State.Idle;
        }
        #endregion
    }
}
