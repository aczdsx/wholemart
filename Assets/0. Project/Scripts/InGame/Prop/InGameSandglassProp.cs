using CS.AudioToolkit;
using PrimeTween;
using RabbitDog.Utility;
using UnityEngine;
using WholeMart.InGame.Effects;
using WholeMart.Pool;

namespace WholeMart.InGame.Prop
{
    public class InGameSandglassProp : SelectableProp
    {
        [SerializeField] private Animator anim;

        public override string ListenerName => name;

        public override int TouchPriority => 0;

        protected override bool IsTouchable => !isLaunched;
        private bool isLaunched = false;

        protected override void OnClick()
        {
            base.OnClick();
            SoundManager.PlaySFX("sfx_ingame_prebooster_start");
            AudioController.Play("sfx_ingame_item_timer", 1f, startTime:1f); // 인게임에서 사용될 때는 연출 시간이 조금 달라서 재생 타이밍 조정을 위해 AudioController를 사용
            //SoundManager.PlaySFX("sfx_ingame_item_timer");
            DisablePhysics();
            isLaunched = true;
            anim.Play("Booster_Ready", 0, 0f);
            Tween.Rotation(transform, new Vector3(0, -90f, -70f), 0.5f).OnComplete(this, self =>
            {
                // var addTime = (float)Facade.Spec.GetOption(eOption.SPEICAL_PROP_STOPWATCH_DURATION, 5);
                // self._context.AddLimitTime(addTime);
                UIEffectMoverFromWorld timeObject;
                {
                    var pool = GameObjectPoolManager.GetPool<UIEffectMoverFromWorld>(GameObjectPoolType.InGameTimeObject);
                    timeObject = pool.Get(self._context.InGameUI.InGameUICanvas.transform);
                }
                timeObject.SetData(self.transform.position, self._context.InGameUI.TimerNode.CachedRectTr, self._context.InGameUI.InGameUICanvas, mover =>
                {
                    var pool = GameObjectPoolManager.GetPool<UIEffectMoverFromWorld>(GameObjectPoolType.InGameTimeObject);
                    pool.Return(mover);
                });

                timeObject.Launch().Forget();
                self.gameObject.SetActive(false);
            });
        }
    }
}
