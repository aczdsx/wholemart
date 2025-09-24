using System;
using UnityEngine;

namespace WholeMart.InGame.Tutorial
{
    public abstract class TutorialBase
    {
        protected InGameTutorial InGameTutorial;
        protected InGameContext Context;
        public bool IsDone { get; protected set; }

        public InGameTutorial.TutorialType TutorialType { get; protected set; } = InGameTutorial.TutorialType.None;

        public TutorialBase(InGameTutorial inGameTutorial, InGameContext context)
        {
            InGameTutorial = inGameTutorial;
            Context = context;
        }

        public abstract void StartTutorial();

        protected async Awaitable DelayCall(float delay, Action action)
        {
            await Awaitable.WaitForSecondsAsync(delay);
            action?.Invoke();
        }

        public virtual void Next()
        {
        }

        public abstract void Kill();
    }
}
