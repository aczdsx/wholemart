using System.Linq;
using UnityEngine;
using WholeMart.InGame.Touch;
using WholeMart.StateMachine;

namespace WholeMart.InGame.State
{
    public class FlowStateInGamePlay : StateBase
    {
        private InGameContext _context;

        public override void StateInit(object owner)
        {
            _context = owner as InGameContext;
        }

        public override void StateStart()
        {
            var stageInfo = _context.EnterInfo.StageInfo;
            #region Play Tutorial
            if (stageInfo.TutorialId != 0 && _context.RetryCount == 0)
            {
                _context.Tutorial.RunTutorial(_context, stageInfo.TutorialId);
            }
            #endregion

        }

        public override void StateRunning(float dt)
        {
            if (_context.IsGamePaused)
                return;

            _context.AddPlayTime(dt);
            if (!_context.Tutorial.IsTutorialRunning)
            {
                _context.DecreaseLimitTime(dt);

                if (_context.CurrentLevel > SpecOptionDict.HintOpenLevel)
                {
                    var isTouching = TouchManager.Instance.IsTouching;
                    if (!isTouching)
                    {
                        _context.HintStatus.Update(dt);
                    }
                    else
                    {
                        _context.HintStatus.CancelHint();
                    }
                }
            }

            if (CheckWinCondition())
            {
                Machine.AddNextState<FlowStateInGameSuccess>();
            }
            else if (CheckLoseCondition())
            {
                Machine.AddNextState<FlowStateInGameFail>();
            }
        }

        public override void StateEnd(bool isForced)
        {
            var lastSlotIdx = _context.SlotController.MaxSlotCount - 1;
            _context.SlotController.GetSlot(lastSlotIdx).PlayWarningAnimation(false);
            _context.InGameMain.TimeWarningEffect.SetActive(false);
            InGameSnapshotStorage.Delete(_context.CurrentLevel);
        }

        private bool CheckWinCondition()
        {
            for (var i = 0; i < _context.AllProps.Count; i++)
            {
                var prop = _context.AllProps[i];
                if (!prop.IsMissionProp)
                    continue;
                
                if (prop.IsDestroyed)
                    continue;
                
                if (prop.IsInField)
                {
                    return false;
                }
            }

            return true;
        }

        private bool CheckLoseCondition()
        {
            return _context.LimitTime <= 0 || _context.SlotController.IsSlotFull();
        }
    }
}
