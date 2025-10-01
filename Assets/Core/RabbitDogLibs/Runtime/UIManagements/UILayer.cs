using System;
using RabbitDog.Utility;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace RabbitDog.UIManagements
{
    public abstract class UILayer : CachedMonoBehaviour
    {
        [SerializeField] protected Animator baseAnimator;
        [SerializeField] private AssetReferenceGameObject[] preloadAddressables;
        
        public AssetReferenceGameObject[] PreloadAddressables => preloadAddressables;
        
        protected event Action<UILayer> EnterEndCallback;
        protected internal event Action<UILayer> ExitEndCallback;

        private bool hasEnterAnimation;
        private bool hasExitAnimation;

        public virtual int Priority => 0;

        public string Key { get; set; }
        public UILayerType UILayerType { get; set; }

        protected internal virtual void Awake()
        {
            if (baseAnimator == null)
            {
                baseAnimator = GetComponent<Animator>();
                if (baseAnimator == null)
                {
                    return;
                }
            }

            foreach (AnimationClip clip in baseAnimator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "StartEnter" || clip.name == "StartExit")
                {
                    if (clip.name == "StartEnter")
                    {
                        hasEnterAnimation = true;
                    }

                    if (clip.name == "StartExit")
                    {
                        hasExitAnimation = true;
                    }

                    var animationEndEvent = new AnimationEvent();
                    animationEndEvent.time = clip.length;
                    animationEndEvent.functionName = "AnimationCompleteHandler";
                    animationEndEvent.stringParameter = clip.name;
                    clip.AddEvent(animationEndEvent);
                }
            }
        }

        protected internal virtual void OnPreEnter(object param)
        {
        }

        protected internal virtual void StartEnterAnimation(Action<UILayer> endCallback)
        {
            if (hasEnterAnimation)
            {
                EnterEndCallback = endCallback;
                baseAnimator.Play("StartEnter");
                return;
            }

            CallAfterDelayFrame(1, endCallback).Forget();
        }

        protected internal virtual void OnPostEnter()
        {
        }

        protected internal virtual void OnPreExit()
        {
        }

        protected internal virtual void StartExitAnimation(Action<UILayer> endCallback)
        {
            if (hasExitAnimation)
            {
                ExitEndCallback = endCallback;
                baseAnimator.Play("StartExit");
                return;
            }

            // exit은 CallAfterDelayFrame으로 호출하면 문제가 생기는 경우가 있다..
            endCallback?.Invoke(this);
        }

        protected internal virtual void OnPostExit()
        {
        }

        protected internal virtual void OnBackButton(ref bool offPrevUI)
        {
            CloseThisUILayer();
        }

        private void AnimationCompleteHandler(string name)
        {
            if (name == "StartEnter")
            {
                Action<UILayer> tempAction = EnterEndCallback;
                EnterEndCallback = null;
                tempAction?.Invoke(this);
            }

            if (name == "StartExit")
            {
                Action<UILayer> tempAction = ExitEndCallback;
                ExitEndCallback = null;
                tempAction?.Invoke(this);
            }
        }

        private async Awaitable CallAfterDelayFrame(int delayFrame, Action<UILayer> endCallback)
        {
            for (int i = 0; i < delayFrame; i++)
            {
                await Awaitable.NextFrameAsync();
            }
            endCallback?.Invoke(this);
        }

        public UILayerExitTask WaitForExit()
        {
            return new UILayerExitTask(this);
        }
        
        protected virtual void CloseThisUILayer()
        {
            SceneUILayerManager.Instance.PopUILayer(this);
        }
    }
}
