using RabbitDog.UIManagements;
using RabbitDog.Utility;
using UnityEngine;
using WholeMart.StateMachine;

namespace WholeMart.InGame.State
{
    public class FlowStateInGameSuccess : StateBase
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

        public async Awaitable StateStartAsync()
        { 
            await Awaitable.WaitForSecondsAsync(2.5f);
            InGameSnapshotStorage.Delete(_context.CurrentLevel);
            SceneUILayerManager.Instance.PushUILayerAsync<PopupLevelClear>(_context).Forget();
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
