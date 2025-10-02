using System;
using System.Collections.Generic;
using UnityEngine;
using WholeMart.InGame.Touch;
using R3;
using RabbitDog.Utility;
using SRF;
using WholeMart.Common;
using WholeMart.InGame.Prop;

namespace WholeMart.InGame.Tutorial
{
    public class TutorialSelectSpring : TutorialBase
    {
        private AssetType assetType;
        public TutorialSelectSpring(InGameTutorial inGameTutorial, InGameContext context) : base(inGameTutorial, context)
        {
            TutorialType = InGameTutorial.TutorialType.Booster_Spring;
            assetType = AssetType.InGameItem2;
        }

        private int prevLayer;
        private IDisposable subscription;
        private int step = 0;

        public override void StartTutorial()
        {
            step = 0;
            var sub1 = Context.Events.OnPropClicked.Take(1).Subscribe(this, (prop, self) =>
            {
                if (prop is not InGameNormalProp)
                    return;
                self.Context.EventPublisher.PropClickBlocked.Value = true;
            });
            var sub2 = Context.Events.OnPropSlotted.Take(1).Subscribe(this, (_, self) => self.FocusBooster());
            subscription = Disposable.Combine(sub1, sub2);
        }

        List<Transform> allBoosterChildren;
        private void FocusBooster()
        {
            step = 1;
            var layer = LayerMask.NameToLayer("TutorialObject");
            TouchManager.Instance.SetLayerMask(InGameTutorial.TutorialCamera, layer);
            InGameTutorial.SetUICanvasRenderMode(RenderMode.ScreenSpaceCamera);
            InGameTutorial.WorldTextDialog.Show("Tutorial_Items_102_1".Localize(), InGameTutorial.BoosterTutorialTargets.tutorialTarget.position);
            InGameTutorial.ShowWorldDimmed();
            var boosterNode = InGameTutorial.BoosterTutorialTargets.boosterNodes[assetType];
            prevLayer = boosterNode.gameObject.layer;
            boosterNode.ShowFingerArrow(true);
            allBoosterChildren = boosterNode.transform.GetAllChildRecursive();
            foreach (var child in allBoosterChildren)
            {
                child.gameObject.layer = layer;
            }
            boosterNode.gameObject.layer = layer;
            subscription = Context.Events.OnBoosterUsed.Where(x => x == AssetType.InGameItem2).Take(1).Subscribe(this, (_, self) => self.BoosterClicked().Forget());
        }

        private async Awaitable BoosterClicked()
        {
            step = 2;
            IsDone = true;
            Context.EventPublisher.PropClickBlocked.Value = false;
            var boosterNode = InGameTutorial.BoosterTutorialTargets.boosterNodes[assetType];
            boosterNode.ShowFingerArrow(false);
            boosterNode.gameObject.layer = prevLayer;
            foreach (var child in allBoosterChildren)
            {
                child.gameObject.layer = prevLayer;
            }
            allBoosterChildren.Clear();
            allBoosterChildren = null;
            InGameTutorial.WorldTextDialog.Hide();
            InGameTutorial.HideWorldDimmed();
            await Awaitable.WaitForSecondsAsync(0.25f);
            InGameTutorial.SetUICanvasRenderMode(RenderMode.ScreenSpaceOverlay);
            InGameTutorial.FinishTutorial();
            TouchManager.Instance.SetDefaultLayerMask();
        }

        public override void Kill()
        {
            if (IsDone)
                return;


            if (step == 0)
            {
                subscription.Dispose();
                Context.EventPublisher.PropClickBlocked.Value = false;
            }
            else if (step == 1)
            {
                subscription.Dispose();
                Context.EventPublisher.PropClickBlocked.Value = false;
                var boosterNode = InGameTutorial.BoosterTutorialTargets.boosterNodes[assetType];
                boosterNode.gameObject.layer = prevLayer;
                foreach (var child in allBoosterChildren)
                {
                    child.gameObject.layer = prevLayer;
                }
                allBoosterChildren.Clear();
                allBoosterChildren = null;
                InGameTutorial.WorldTextDialog.Hide();
                InGameTutorial.HideWorldDimmed();
                InGameTutorial.SetUICanvasRenderMode(RenderMode.ScreenSpaceOverlay);
                TouchManager.Instance.SetDefaultLayerMask();
            }

        }
    }
}
