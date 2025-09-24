using UnityEngine;
using System.Collections.Generic;
using RabbitDog.Utility;
using WholeMart.InGame.Effect;
using WholeMart.Pool;
using WholeMart.StateMachine;

namespace WholeMart.InGame.State
{
    public class FlowStateInGameContinue : StateBase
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
            Dictionary<PropType, int> boosterCount = new();
            // foreach (var reward in InitData.CurrentBonusTry.RewardGroups)
            // {
            //     if (reward.reward_type == RewardType.Booster)
            //     {
            //         var booster = SpecDataManager.Instance.GetBooster(reward.reward_id);
            //         boosterCount.TryAdd(booster.booster_type, 0);
            //         boosterCount[booster.booster_type] = (int)reward.reward_amount;
            //     }
            // }
            var isTimeOver = _context.LimitTime <= 0;
            var addTime = isTimeOver ? SpecOptionDict.LevelFailAddTime : 0;
            var clearSlot = !isTimeOver;

            // 부스터 생성
            foreach (var (propType, count) in boosterCount)
            {
                if (propType == PropType.None)
                    continue;

                _context.GenerateSpecialProps(propType, count);
            }

            if (clearSlot)
            {
                await _context.SlotController.RunClearAllSlotsAsync();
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
            InGameSnapshotStorage.Delete(_context.EnterInfo.StageInfo.StageId);
        }
    }
}
