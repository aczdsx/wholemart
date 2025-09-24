using System;
using PrimeTween;
using R3;
using RabbitDog.Utility;
using SRF;
using UnityEngine;
using WholeMart.Common;
using WholeMart.InGame.Touch;
using WholeMart.InGame.UI;

namespace WholeMart.InGame.Tutorial
{
    public class TutorialSelectProp : TutorialBase
    {
        public TutorialSelectProp(InGameTutorial inGameTutorial, InGameContext context) : base(inGameTutorial, context)
        {
            TutorialType = InGameTutorial.TutorialType.SelectProp;
        }

        private int step = 0;
        private IDisposable subscription;

        public override void StartTutorial()
        {
            step = 0;
            var layer = LayerMask.NameToLayer("TutorialObject");
            TouchManager.Instance.SetLayerMask(InGameTutorial.TutorialCamera, layer);
            InGameTutorial.SetUICanvasRenderMode(RenderMode.ScreenSpaceCamera);
            InGameTutorial.WorldTextDialog.Show("Tutorial_BasicControl_1".Localize(), Vector3.back * -2.5f);
            InGameTutorial.ShowWorldDimmed();
            var props = Context.AllProps;
            props[0].gameObject.SetLayerRecursive(layer);
            props[1].gameObject.SetLayerRecursive(layer);
            props[2].gameObject.SetLayerRecursive(layer);
            props[0].ShowOutline();
            props[1].ShowOutline();
            props[2].ShowOutline();
            subscription = Context.Events.OnPropMerged.Take(1).Subscribe(this, (_, self) => self.OnPropMerged().Forget());
        }

        private async Awaitable OnPropMerged()
        {
            step = 1;
            InGameTutorial.WorldTextDialog.Hide();
            InGameTutorial.HideWorldDimmed();
            await Awaitable.WaitForSecondsAsync(0.25f);

            // Show Objective UI
            InGameTutorial.SetUICanvasRenderMode(RenderMode.ScreenSpaceOverlay);
            var ui = InGameTutorial.UITextDialog;
            var targets = InGameTutorial.ObjectiveTutorialTargets;

            targets.objectiveGroup.overrideSorting = true;
            targets.objectiveGroup.sortingOrder = 1;
            var missions = targets.objectiveGroup.GetComponentsInChildren<InGameMissionUI>();
            var target = missions[missions.Length / 2];
            ui.Dialog.SetSimpleDialog(targets.tutorialTarget.position, "Tutorial_BasicControl_2".Localize(), target.transform, isTopArrow: true);
            ui.canvasRoot.SetActive(true);
            ui.dimmedImage.color = new Color(0f, 0f, 0f, 0f);
            ui.dimmedImage.gameObject.SetActive(true);
            Tween.Alpha(ui.dimmedImage, 0.8f, 0.25f);
        }

        public override void Next()
        {
            step = 2;
            IsDone = true;
            InGameTutorial.ObjectiveTutorialTargets.objectiveGroup.overrideSorting = false;
            InGameTutorial.ObjectiveTutorialTargets.objectiveGroup.sortingOrder = 0;
            Tween.Alpha(InGameTutorial.UITextDialog.dimmedImage, 0f, 0.25f).OnComplete(this, self =>
            {
                self.InGameTutorial.UITextDialog.canvasRoot.SetActive(false);
                self.InGameTutorial.FinishTutorial();
                TouchManager.Instance.SetDefaultLayerMask();
            });
        }

        public override void Kill()
        {
            if (IsDone)
                return;

            if (step == 0)
            {
                subscription?.Dispose();
                InGameTutorial.WorldTextDialog.Hide();
                InGameTutorial.HideWorldDimmed();
                InGameTutorial.SetUICanvasRenderMode(RenderMode.ScreenSpaceOverlay);
                TouchManager.Instance.SetDefaultLayerMask();
            }
            else if (step == 1)
            {
                InGameTutorial.ObjectiveTutorialTargets.objectiveGroup.overrideSorting = false;
                InGameTutorial.ObjectiveTutorialTargets.objectiveGroup.sortingOrder = 0;
                Tween.Alpha(InGameTutorial.UITextDialog.dimmedImage, 0f, 0f);
                InGameTutorial.UITextDialog.canvasRoot.SetActive(false);
            }
        }
    }
}
