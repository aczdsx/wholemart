using System;
using System.Runtime.CompilerServices;

namespace RabbitDog.UIManagements
{
    public struct UILayerExitTask
    {
        public UILayer uiLayer;

        public UILayerExitTask(UILayer uiLayer)
        {
            this.uiLayer = uiLayer;
        }

        public UILayerExitAwaiter GetAwaiter()
        {
            return new UILayerExitAwaiter(this);
        }
    }

    public sealed class UILayerExitAwaiter : INotifyCompletion
    {
        private readonly UILayer uiLayer;
        private Action continuation;

        public UILayerExitAwaiter(in UILayerExitTask task)
        {
            uiLayer = task.uiLayer;
            uiLayer.ExitEndCallback += OnUILayerClosed;
        }

        public bool IsCompleted { get; private set; }

        public void GetResult() { }

        public void OnCompleted(Action continuation)
        {
            if (IsCompleted)
            {
                continuation?.Invoke();
                return;
            }

            this.continuation += continuation;
        }

        private void OnUILayerClosed(UILayer obj)
        {
            uiLayer.ExitEndCallback -= OnUILayerClosed;
            IsCompleted = true;

            var cachedContinuation = continuation;
            continuation = null;
            cachedContinuation?.Invoke();
        }
    }
}
