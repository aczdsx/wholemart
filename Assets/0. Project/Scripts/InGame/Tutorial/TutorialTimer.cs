using PrimeTween;
using UnityEngine;
using WholeMart.Common;

namespace WholeMart.InGame.Tutorial
{
    public class TutorialTimer : TutorialBase
    {
        public TutorialTimer(InGameTutorial inGameTutorial, InGameContext context) : base(inGameTutorial, context)
        {
            TutorialType = InGameTutorial.TutorialType.Timer;
        }

        public override void StartTutorial()
        {
            var ui = InGameTutorial.UITextDialog;
            var targets = InGameTutorial.TimerTutorialTargets;

            targets.timer.overrideSorting = true;
            targets.timer.sortingOrder = 1;
            ui.Dialog.SetSimpleDialog(targets.tutorialTarget.position, "Tutorial_Timelimit_1".Localize(), targets.timer.transform, isTopArrow: true);
            ui.canvasRoot.SetActive(true);
            ui.dimmedImage.color = new Color(0f, 0f, 0f, 0f);
            ui.dimmedImage.gameObject.SetActive(true);
            Tween.Alpha(ui.dimmedImage, 0.8f, 0.25f);
        }

        public override void Next()
        {
            IsDone = true;
            InGameTutorial.TimerTutorialTargets.timer.overrideSorting = false;
            InGameTutorial.TimerTutorialTargets.timer.sortingOrder = 0;
            Tween.Alpha(InGameTutorial.UITextDialog.dimmedImage, 0f, 0.25f).OnComplete(this, self =>
            {
                self.InGameTutorial.UITextDialog.canvasRoot.SetActive(false);
                self.InGameTutorial.FinishTutorial();
            });
        }

        public override void Kill()
        {
            if (IsDone)
                return;

            InGameTutorial.TimerTutorialTargets.timer.overrideSorting = false;
            InGameTutorial.TimerTutorialTargets.timer.sortingOrder = 0;
            Tween.Alpha(InGameTutorial.UITextDialog.dimmedImage, 0f, 0f);
            InGameTutorial.UITextDialog.canvasRoot.SetActive(false);
        }
    }
}
