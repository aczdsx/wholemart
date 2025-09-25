using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using WholeMart.InGame.UI;

namespace WholeMart.InGame.Effect
{
    public class FreezeEffect : MonoBehaviour
    {
        [SerializeField] private Animator anim;
        private ParticleSystem[] particles;

        private float duration;
        private float elapsedTime;

        public bool IsFreezing => elapsedTime > 0f;
        private HudItemFreezingBeam hud;

        private AsyncOperationHandle<GameObject> handle;

        private void Awake()
        {
            particles = GetComponentsInChildren<ParticleSystem>();
        }

        public void SetBullet(AsyncOperationHandle<GameObject> handle)
        {
            this.handle = handle;
        }

        public void AddTime(float time)
        {
            elapsedTime += time;
            duration = elapsedTime;
        }

        public async Awaitable RunEffect(InGameContext context, Transform launchStartTr)
        {
            var mover = this.handle.Result.GetComponent<UIEffectMoverFromWorld>();
            var handle = this.handle;
            mover.SetData(launchStartTr.position, context.InGameMain.TimerNode.CachedRectTr, context.InGameMain.InGameUICanvas, mover =>
            {
                Destroy(handle.Result);
                handle.Release();
            });
            await mover.Launch();
            var currentClip = anim.GetCurrentAnimatorClipInfo(0);
            if (currentClip.Length == 0 || currentClip[0].clip == null || currentClip[0].clip.name == "Fxa_Item_Frozen_Idle")
            {
                anim.Play("Start");
                for (var i = 0; i < particles.Length; i++)
                {
                    particles[i].Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                    particles[i].Play();
                }
            }
            hud = context.InGameMain.HudItemFreezingBeam;
            hud.gameObject.SetActive(true);
        }

        public void OnUpdate(float deltaTime)
        {
            if (elapsedTime <= 0f)
                return;

            elapsedTime -= deltaTime;
            if (elapsedTime <= 0f)
            {
                elapsedTime = 0f;
                anim.Play("End");
            }

            hud.SetValue(duration, elapsedTime);
        }
    }
}
