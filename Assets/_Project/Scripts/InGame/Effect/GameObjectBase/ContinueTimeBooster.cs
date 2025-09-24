using System.Collections.Generic;
using RabbitDog.Utility;
using UnityEngine;
using WholeMart.InGame.Effects;
using WholeMart.Pool;

namespace WholeMart.InGame.Effect
{
    public class ContinueTimeBooster : MonoBehaviour
    {
        [SerializeField] private GameObject timeGenPoint;

        private UIEffectMoverFromWorld[] timeObjects;
        private Canvas inGameUICanvas;
        private InGameContext context;

        public void Initialize(InGameContext context)
        {
            this.context = context;
            inGameUICanvas = context.InGameUI.InGameUICanvas;
            inGameUICanvas.renderMode = RenderMode.ScreenSpaceCamera;

            if (timeGenPoint != null)
            {
                CreateTimeAsync();
            }
        }

        private void CreateTimeAsync()
        {
            var pool = GameObjectPoolManager.GetPool<UIEffectMoverFromWorld>(GameObjectPoolType.InGameTimeObject);
            timeObjects = new UIEffectMoverFromWorld[3];
            for (var i = 0; i < 3; i++)
            {
                timeObjects[i] = pool.Get(inGameUICanvas.transform);
                timeObjects[i].gameObject.SetActive(false);
                timeObjects[i].transform.localPosition = Vector3.zero;
                timeObjects[i].transform.localRotation = Quaternion.identity;
            }
        }

        private bool animRunning = false;
        private int timerAddTime = 0;

        public async Awaitable RunAnimation(int timerAddTime)
        {
            SoundManager.PlaySFX("sfx_ingame_prebooster_start");
            animRunning = true;
            this.timerAddTime = timerAddTime;

            while (!animRunning)
            {
                // Wait for the animation to end
                await Awaitable.NextFrameAsync();
            }
        }

        public void OnAnimEnd()
        {
            if (!animRunning)
                return;
            animRunning = false;
            inGameUICanvas.renderMode = RenderMode.ScreenSpaceOverlay;

            if (timeGenPoint != null)
            {
                TimeLaunchAsync().Forget();
            }
            Destroy(gameObject);
        }

        private async Awaitable TimeLaunchAsync()
        {
            var awaitableList = new List<Awaitable>();
            for (var i = 0; i < timeObjects.Length; i++)
            {
                if (timeObjects[i] == null)
                    continue;

                timeObjects[i].gameObject.SetActive(true);
                timeObjects[i].SetData(timeGenPoint.transform.position, context.InGameUI.TimerNode.CachedRectTr, inGameUICanvas, mover =>
                {
                    var pool = GameObjectPoolManager.GetPool<UIEffectMoverFromWorld>(GameObjectPoolType.InGameTimeObject);
                    pool.Return(mover);
                });

                awaitableList.Add(timeObjects[i].Launch());
            }

            for (var i = 0; i < awaitableList.Count; i++)
            {
                await awaitableList[i];
            }
            context.AddLimitTime(timerAddTime);
        }
    }
}
