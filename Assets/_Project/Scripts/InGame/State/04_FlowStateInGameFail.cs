using System;
using RabbitDog.Utility;
using UnityEngine;
using WholeMart.StateMachine;

namespace WholeMart.InGame.State
{
    public class FlowStateInGameFail : StateBase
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

            // var popup = await PopupManager.Show(ePopupType.BATTLE_FAIL);
            // var failPopup = popup.CastObj<PopupBattleFail>();
            // failPopup.SetWholeMartData(isTimeOver ? eFailType.TIMEOUT : eFailType.BOMB, _context, FailPopupCallback);
        }

        private void FailPopupCallback(bool isRetry, bool withAd)
        {
            if (!isRetry)
                return;

            if (withAd)
                Machine.AddNextState<FlowStateInGameAdContinue>();
            else
                Machine.AddNextState<FlowStateInGameContinue>();
        }

        public override void StateRunning(float dt)
        {
        }

        public override void StateEnd(bool isForced)
        {
            InGameSnapshotStorage.Delete(_context.EnterInfo.StageInfo.StageId);
        }
    }
}
