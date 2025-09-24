using SRF;
using UnityEngine;
using WholeMart.InGame.Touch;
using R3;
using RabbitDog.Utility;
using WholeMart.Common;

namespace WholeMart.InGame.Tutorial
{
    public class TutorialSelectBooster : TutorialBase
    {
        private AssetType itemType;
        private string localKey;

        public TutorialSelectBooster(InGameTutorial inGameTutorial, InGameContext context, InGameTutorial.TutorialType tutorialType) : base(inGameTutorial, context)
        {
            TutorialType = tutorialType;

            if (tutorialType == InGameTutorial.TutorialType.Booster_Vacuum)
            {
                itemType = AssetType.InGameItem1;
                localKey = "Tutorial_Items_101_1";
            }
            else if (tutorialType == InGameTutorial.TutorialType.Booster_Fan)
            {
                itemType = AssetType.InGameItem3;
                localKey = "Tutorial_Items_103_1";
            }
            else if (tutorialType == InGameTutorial.TutorialType.Booster_IceGun)
            {
                itemType = AssetType.InGameItem4;
                localKey = "Tutorial_Items_104_1";
            }
        }

        private int prevLayer;

        public override void StartTutorial()
        {
            var layer = LayerMask.NameToLayer("TutorialObject");
            TouchManager.Instance.SetLayerMask(InGameTutorial.TutorialCamera, layer);
            InGameTutorial.SetUICanvasRenderMode(RenderMode.ScreenSpaceCamera);
            InGameTutorial.WorldTextDialog.Show(localKey.Localize(), InGameTutorial.BoosterTutorialTargets.tutorialTarget.position);
            InGameTutorial.ShowWorldDimmed();
            var boosterNode = InGameTutorial.BoosterTutorialTargets.boosterNodes[itemType];
            boosterNode.ShowFingerArrow(true);
            prevLayer = boosterNode.gameObject.layer;
            boosterNode.gameObject.SetLayerRecursive(layer);
            Context.Events.OnBoosterUsed.Where(this, (x, self) => x == self.itemType).Take(1).Subscribe(this, (_, self) => self.BoosterClicked().Forget());
        }

        private async Awaitable BoosterClicked()
        {
            IsDone = true;
            var boosterNode = InGameTutorial.BoosterTutorialTargets.boosterNodes[itemType];
            boosterNode.ShowFingerArrow(false);
            boosterNode.gameObject.SetLayerRecursive(prevLayer);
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

            var boosterNode = InGameTutorial.BoosterTutorialTargets.boosterNodes[itemType];
            boosterNode.gameObject.SetLayerRecursive(prevLayer);
            InGameTutorial.WorldTextDialog.Hide();
            InGameTutorial.HideWorldDimmed();
            InGameTutorial.SetUICanvasRenderMode(RenderMode.ScreenSpaceOverlay);
            TouchManager.Instance.SetDefaultLayerMask();
        }
    }
}
