using System;
using System.Collections.Generic;
using RabbitDog.Utility;
using UnityEngine;
using WholeMart.InGame.Effect;
using WholeMart.InGame.Prop;

namespace WholeMart.InGame.Effect
{
    public class PreBoosterController : MonoBehaviour
    {
        [Flags]
        public enum PreBoosterType
        {
            Rocket  = 0b01,
            Time    = 0b10,
        }

        [SerializeField] private Transform rocketGenPoint;
        [SerializeField] private Transform timeGenPoint;
        [SerializeField] private PreBoosterType preBoosterType;

        private RocketLauncher rocketLauncher;
        private UIEffectMoverFromWorld[] timeObjects;
        private InGameContext context;
        private List<InGameNormalProp> targets = null;
        private bool animRunning = false;

        private void Awake()
        {
            animRunning = true;
            SoundManager.PlaySFX("sfx_ingame_prebooster_start");
        }

        private void OnDestroy()
        {
            rocketLauncher = null;
        }

        public void Initialize(InGameContext context, List<InGameNormalProp> targets)
        {
            this.targets = targets;
            this.context = context;
            context.InGameMain.InGameUICanvas.renderMode = RenderMode.ScreenSpaceCamera;

            if ((preBoosterType & PreBoosterType.Rocket) == PreBoosterType.Rocket)
            {
                rocketLauncher = RocketLauncher.Create(targets.Count, RocketType.Default);
            }
            if ((preBoosterType & PreBoosterType.Time) == PreBoosterType.Time)
            {
                CreateTimeObjects();
            }
        }

        private void CreateTimeObjects()
        {
            var pool = GameObjectPoolManager.GetPool<UIEffectMoverFromWorld>(EffectAddress.InGameTimeObject);
            timeObjects = new UIEffectMoverFromWorld[3];
            for (var i = 0; i < 3; i++)
            {
                timeObjects[i] = pool.Get(context.InGameMain.InGameUICanvas.transform);
                timeObjects[i].gameObject.SetActive(false);
                timeObjects[i].transform.localPosition = Vector3.zero;
                timeObjects[i].transform.localRotation = Quaternion.identity;
            }
            SoundManager.PlaySFX("sfx_ingame_item_timer");
        }

        public async Awaitable WaitForAnimationEnd()
        {
            while (animRunning)
            {
                // Wait for the animation to end
                await Awaitable.NextFrameAsync();
            }
        }

        public void OnAnimEnd()
        {
            if (!animRunning)
                return;

            context.InGameMain.InGameUICanvas.renderMode = RenderMode.ScreenSpaceOverlay;

            if ((preBoosterType & PreBoosterType.Rocket) == PreBoosterType.Rocket)
            {
                rocketLauncher.SetTargets(targets);
                rocketLauncher.LaunchStart(rocketGenPoint);
            }

            if ((preBoosterType & PreBoosterType.Time) == PreBoosterType.Time)
            {
                _ = TimeLaunchAsync();
            }
            animRunning = false;
        }

        private async Awaitable TimeLaunchAsync()
        {
            var awaitableList = new List<Awaitable>();
            for (var i = 0; i < timeObjects.Length; i++)
            {
                if (timeObjects[i] == null)
                    continue;

                timeObjects[i].gameObject.SetActive(true);
                timeObjects[i].SetData(timeGenPoint.transform.position, context.InGameMain.TimerNode.CachedRectTr, context.InGameMain.InGameUICanvas, mover =>
                {
                    try
                    {
                        var pool = GameObjectPoolManager.GetPool<UIEffectMoverFromWorld>(EffectAddress.InGameTimeObject);
                        pool.Return(mover);
                    }
                    catch
                    {
                        // ignored
                    }
                });

                awaitableList.Add(timeObjects[i].Launch());
            }

            for (var i = 0; i < awaitableList.Count; i++)
            {
                await awaitableList[i];
            }

            var timeAdd = SpecOptionDict.ReadyBoosterTimeAddAmount;
            context.AddLimitTime(timeAdd);
        }
    }
}
