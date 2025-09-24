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
            // var awaitable = _context.BattleData.ClearStage();
            await Awaitable.WaitForSecondsAsync(1.5f);
            // await awaitable;

            InGameSnapshotStorage.Delete(_context.CurrentLevel);

            // PopupManager.Show(ePopupType.BATTLE_CLEAR).ContinueWith((p, self) => p.CastObj<PopupBattleClear_WholeMart>().SetData(self._context), this);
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
