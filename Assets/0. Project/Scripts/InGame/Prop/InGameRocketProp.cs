using PrimeTween;
using UnityEngine;
using WholeMart.InGame.Effects;

namespace WholeMart.InGame.Prop
{
    public class InGameRocketProp : SelectableProp
    {
        [SerializeField] private RocketType rocketType = RocketType.Default;
        [SerializeField] private Animator anim;
        public override string ListenerName => name;

        public override int TouchPriority => 0;

        public RocketType RocketType => rocketType;

        protected override bool IsTouchable => !isLaunched;

        bool isLaunched = false;

        private RocketLauncher rocketLauncher;

        private int targetGroupCount = 1;

        public override void Awake()
        {
            base.Awake();
            if (rocketType == RocketType.Ad)
            {
                // targetGroupCount = (int)Facade.Spec.GetOption("AD_BOOSTER_VALUE", 5);
            }
            rocketLauncher = RocketLauncher.Create(targetGroupCount * 3, rocketType);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (!isLaunched)
            {
                rocketLauncher?.Dispose();
            }
            rocketLauncher = null;
        }

        protected override void OnClick()
        {
            base.OnClick();
            SoundManager.PlaySFX("sfx_ingame_prebooster_start");
            DisablePhysics();
            isLaunched = true;
            var targets = _context.GetAbleToTargetProps(targetGroupCount);
            rocketLauncher.SetTargets(targets);
            anim.Play("Booster_Ready", 0, 0f);
            
            Tween.Rotation(transform, new Vector3(0, -90f, -70f), 0.5f).OnComplete(this, self =>
            {
                self.rocketLauncher.LaunchStart(self.transform);
                self.gameObject.SetActive(false);
            });
        }
    }
}
