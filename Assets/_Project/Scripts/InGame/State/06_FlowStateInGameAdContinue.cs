using UnityEngine;
using RabbitDog.Utility;
using WholeMart.InGame.Effect;
using WholeMart.Pool;
using WholeMart.StateMachine;

namespace WholeMart.InGame.State
{
    public class FlowStateInGameAdContinue : StateBase
    {
        private InGameContext _context;

        public override void StateInit(object owner)
        {
            _context = owner as InGameContext;
        }

        public override void StateStart()
        {
            StateStartAsync().Forget();
        }

        private async Awaitable StateStartAsync()
        {
            var isTimeOver = _context.LimitTime <= 0;
            var addTime = isTimeOver ? SpecOptionDict.AdContinueBonusTime : 0;
            var clearSlot = !isTimeOver;

            if (clearSlot)
            {
                var prop = _context.SlotController.PopLastSlottedProp();
                await prop.PopFromSlot();
            }
            else
            {
                var pool = await GameObjectPoolManager.GetPoolAsync<ContinueTimeBooster>(GameObjectPoolType.InGameContinueTimeBooster);
                var comp = pool.Get(null);
                comp.Initialize(_context);
                await comp.RunAnimation(addTime);
                await Awaitable.WaitForSecondsAsync(3.5f);
                GameObjectPoolManager.ReleasePool(pool).Forget();
            }

            _context.RetryCount++;

            Machine.AddNextState<FlowStateInGamePlay>();
        }

        public override void StateRunning(float dt)
        {
        }

        public override void StateEnd(bool isForced)
        {
            InGameSnapshotStorage.Delete(_context.CurrentLevel);
        }
    }
}
