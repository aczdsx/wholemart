using EPOOutline;
using PrimeTween;
using UnityEngine;
using WholeMart.Common;
using WholeMart.InGame.Touch;

namespace WholeMart.InGame.Prop
{
    public abstract class SelectableProp : PropBase, ITouchListener
    {
        [SerializeField] protected Transform scaleTransform;
        [SerializeField] private Transform hintScaleTransform;

        public abstract string ListenerName { get; }
        public abstract int TouchPriority { get; }

        protected virtual bool IsTouchable { get; } = true;
        protected bool IsSelected { get; private set; } = false;

        protected Vector3 originalScale;
        protected Outlinable outlinable;
        protected Vector3 scaleTransformOriginalScale;
        protected Vector3 hintScaleTransformOriginalScale;
        private Sequence outlineFadeSeq;

        public Transform TargetableTransform => scaleTransform;

        public override void Awake()
        {
            base.Awake();
            if (scaleTransform == null)
            {
                scaleTransform = transform;
            }
            originalScale = transform.localScale;
            scaleTransformOriginalScale = scaleTransform.localScale;
            if (hintScaleTransform == null)
            {
                hintScaleTransform = scaleTransform;
            }
            hintScaleTransformOriginalScale = hintScaleTransform.localScale;
            TouchManager.AddTouchable(this);

            outlinable = propRenderer.gameObject.AddComponent<Outlinable>();
            outlinable.AddRenderer(propRenderer);
            outlinable.enabled = false;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            TouchManager.RemoveTouchable(this);
        }

        public void SetSelectable(bool isSelectable)
        {
            if (isSelectable)
            {
                TouchManager.AddTouchable(this);
            }
            else
            {
                TouchManager.RemoveTouchable(this);
            }
        }

        public virtual bool TouchBegan(Vector3 touchPos)
        {
            if (!IsTouchable)
                return false;

            IsSelected = true;
            OnSelect();
            return true;
        }

        public virtual bool TouchMoved(Vector3 startTouchPos, Vector3 touchPos, Vector3 deltaPos)
        {
            if (!IsTouchable)
                return false;

            if (!IsSelected)
            {
                IsSelected = true;
                OnSelect();
            }

            return true;
        }

        public virtual bool TouchEnded(Vector3 startTouchPos, Vector3 touchPos)
        {
            bool tempIsSelected = IsSelected;
            TouchCanceled();

            if (tempIsSelected)
            {
                OnClick();
            }

            return true;
        }

        public virtual void TouchCanceled()
        {
            if (!IsSelected)
                return;

            IsSelected = false;
            OnDeselect();
        }

        protected virtual void OnSelect()
        {
            scaleTransform.localScale = scaleTransformOriginalScale * 1.15f;
            ShowOutline();
            HapticPatternsHelper.PlaySoftHaptic();
        }

        public virtual void ForceClick()
        {
            OnClick();
        }

        protected virtual void OnClick()
        {
            _context.EventPublisher.PropClickedSubject.OnNext(this);
        }

        protected virtual void OnDeselect()
        {
            scaleTransform.localScale = scaleTransformOriginalScale;
            HideOutline();
        }

        public void ShowOutline()
        {
            if (outlineFadeSeq.isAlive)
            {
                outlineFadeSeq.Complete();
            }

            outlinable.enabled = true;
            outlinable.OutlineParameters.DilateShift = 1f;
            InGameManager.Instance.EnableOutliner();
        }

        public void HideOutline()
        {
            if (outlineFadeSeq.isAlive)
            {
                outlineFadeSeq.Complete();
            }

            if (outlinable.enabled)
            {
                InGameManager.Instance.DisableOutliner();
                outlinable.enabled = false;
            }
        }

        public void FadeInOutline(float duration)
        {
            if (outlinable.enabled)
                return;

            if (outlineFadeSeq.isAlive)
            {
                outlineFadeSeq.Complete();
            }

            InGameManager.Instance.EnableOutliner();
            outlinable.enabled = true;
            if (duration <= 0f)
                outlinable.OutlineParameters.DilateShift = 1f;
            else
            {
                outlinable.OutlineParameters.DilateShift = 0f;
                outlineFadeSeq = Sequence.Create()
                    .Chain(Tween.Custom(this, outlinable.OutlineParameters.DilateShift, 1f, duration, (self, x) =>
                    {
                        self.outlinable.OutlineParameters.DilateShift = x;
                    }, Ease.InSine))
                    .Insert(0, Tween.Scale(hintScaleTransform, hintScaleTransformOriginalScale * 1.15f, duration, Ease.InSine))
                    .OnComplete(this, self =>
                    {
                        self.outlinable.OutlineParameters.DilateShift = 1f;
                        self.hintScaleTransform.localScale = self.hintScaleTransformOriginalScale * 1.15f;
                    });
            }
        }

        public void FadeOutOutline(float duration)
        {
            if (!outlinable.enabled)
                return;

            if (outlineFadeSeq.isAlive)
            {
                outlineFadeSeq.Complete();
            }

            if (duration <= 0f)
                outlinable.OutlineParameters.DilateShift = 0f;
            else
            {
                outlineFadeSeq = Sequence.Create()
                    .Chain(Tween.Custom(this, outlinable.OutlineParameters.DilateShift, 0f, duration, (self, x) =>
                    {
                        self.outlinable.OutlineParameters.DilateShift = x;
                    }, Ease.OutSine))
                    .Insert(0f, Tween.Scale(hintScaleTransform, hintScaleTransformOriginalScale, duration, Ease.OutSine))
                    .OnComplete(this, self =>
                    {
                        if (self.outlinable.enabled)
                        {
                            InGameManager.Instance.DisableOutliner();
                            self.outlinable.enabled = false;
                        }

                        self.outlinable.OutlineParameters.DilateShift = 1f;
                        self.hintScaleTransform.localScale = self.hintScaleTransformOriginalScale;
                    });
            }

        }
    }
}
