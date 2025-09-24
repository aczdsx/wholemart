using System;
using R3;
using SRF;
using UnityEngine;
using WholeMart.Common;
using WholeMart.InGame.Effects;
using WholeMart.InGame.Prop;
using WholeMart.InGame.Touch;

namespace WholeMart.InGame.Tutorial
{
    public class TutorialSelectAdRocket : TutorialBase
    {
        public TutorialSelectAdRocket(InGameTutorial inGameTutorial, InGameContext context) : base(inGameTutorial, context)
        {
            TutorialType = InGameTutorial.TutorialType.Booster_AdRocket;
        }

        private int step = 0;
        private IDisposable subscription;
        private int prevLayer;
        private InGameRocketProp adRocket = null;

        public override void StartTutorial()
        {
            adRocket = null;
            var props = Context.AllSpecialProps;
            for (var i = 0; i < props.Count; i++)
            {
                if (props[i] is InGameRocketProp rocket)
                {
                    if (rocket.RocketType == RocketType.Ad)
                    {
                        adRocket = rocket;
                    }
                }
            }

            if (adRocket == null)
            {
                IsDone = true;
                InGameTutorial.FinishTutorial();
                return;
            }

            step = 0;
            var layer = LayerMask.NameToLayer("TutorialObject");
            TouchManager.Instance.SetLayerMask(InGameTutorial.TutorialCamera, layer);
            prevLayer = adRocket.gameObject.layer;
            adRocket.gameObject.SetLayerRecursive(layer);
            adRocket.ShowOutline();
            InGameTutorial.SetUICanvasRenderMode(RenderMode.ScreenSpaceCamera);
            InGameTutorial.WorldTextDialog.Show("Tutorial_Ad_Booster_1".Localize(), Vector3.back * 8f);
            InGameTutorial.ShowWorldDimmed();

            subscription = Context.Events.OnPropClicked.Subscribe(this, (prop, self) => self.OnPropClicked(prop));
        }

        private void OnPropClicked(PropBase prop)
        {
            if (prop is not InGameRocketProp rocket)
                return;
            if (rocket.RocketType != RocketType.Ad)
                return;

            step = 1;
            InGameTutorial.WorldTextDialog.Hide();
            TouchManager.Instance.SetDefaultLayerMask();
            adRocket.gameObject.SetLayerRecursive(prevLayer);
            InGameTutorial.HideWorldDimmed();
            InGameTutorial.SetUICanvasRenderMode(RenderMode.ScreenSpaceOverlay);
            subscription?.Dispose();
            InGameTutorial.FinishTutorial();
            IsDone = true;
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
        }
    }
}
