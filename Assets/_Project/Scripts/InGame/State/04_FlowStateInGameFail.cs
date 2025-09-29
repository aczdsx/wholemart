using System;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using UnityEngine;
using WholeMart.StateMachine;
using WholeMart.UI;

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
            var isTimeOver = _context.LimitTime <= 0;
            var popupData = new PopupLevelFail.PopupData
            {
                failType = isTimeOver ? InGameFailType.TimeOver : InGameFailType.FullOfSlot,
                context = _context,
                closeCallback = FailPopupCallback
            };
            if (isTimeOver)
            {
                SceneUILayerManager.Instance.PushUILayerAsync<PopupLevelFail_Time>(popupData).Forget();
            }
            else
            {
                SceneUILayerManager.Instance.PushUILayerAsync<PopupLevelFail_Slot>(popupData).Forget();
            }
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
