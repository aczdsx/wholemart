using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Pool;
using WholeMart.Common;
using WholeMart.InGame.Effect;
using WholeMart.InGame.Effects;
using WholeMart.InGame.Prop;
using WholeMart.Pool;
using WholeMart.StateMachine;
using Object = UnityEngine.Object;

namespace WholeMart.InGame.State
{
    public class FlowStateInGameStart : StateBase
    {
        private InGameContext _context;

        public override void StateInit(object owner)
        {
            _context = owner as InGameContext;
        }

        public override void StateStart()
        {
            //Appsflyer 앱이벤트
            if (_context.EnterInfo.FailCount == 0)
            {
                switch (_context.EnterInfo.StageInfo.StageId)
                {
                    case 1: AppsflyerManager.Instance.SendStageStartEvent(1); break;
                    case 3: AppsflyerManager.Instance.SendStageStartEvent(3); break;
                    case 5: AppsflyerManager.Instance.SendStageStartEvent(5); break;
                    case 10: AppsflyerManager.Instance.SendStageStartEvent(10); break;
                    case 20: AppsflyerManager.Instance.SendStageStartEvent(20); break;
                }
            }

            // 게임 초기 흐름
            RunGameStartSequence().Forget();
        }

        private async Awaitable RunGameStartSequence()
        {
            // 프랍 생성
            _context.GenerateProps();
            await Awaitable.WaitForSecondsAsync(0.5f);

            var enterInfo = _context.EnterInfo;

            #region Show Streak Reward
            var streakCount = enterInfo.CurrentStreakCount;
            if (streakCount > 0)
            {
                streakCount = Mathf.Clamp(streakCount, 0, SpecDataManager.Instance.TWinningStreak.All.Max(x => x.count));
                using var _ = ListPool<TWinningStreak>.Get(out var streaks);
                SpecDataManager.Instance.GetByWinningStreak(streakCount, streaks);
                foreach (var reward in streaks)
                {
                    var propType = reward.prop_type.ToPropType();
                    if (propType == PropType.None)
                        continue;
                    _context.GenerateSpecialProps(propType, (int)reward.prop_count);
                }
            }
            #endregion

            #region Show Ad Boost
            if (enterInfo.IsAdBoost)
            {
                _context.GenerateSpecialProps(PropType.Booster_Rocket_AD, 1);
            }
            #endregion

            #region Challenge Collection
            if (enterInfo.CurrentChallengeInfo.PropCount > 0)
            {
                var propType = enterInfo.CurrentChallengeInfo.PropType;
                _context.GenerateSpecialProps(propType, enterInfo.CurrentChallengeInfo.PropCount);
            }
            #endregion

            #region Show PreBooster Popup
            if (enterInfo.IsUseReadyRocket || enterInfo.IsUseReadySandglass)
            {
                List<InGameNormalProp> targets = new List<InGameNormalProp>();

                bool useRocket = enterInfo.IsUseReadyRocket;
                bool useSandglass = enterInfo.IsUseReadySandglass;

                if (useRocket)
                {
                    var count = SpecOptionDict.ReadyBoosterRocketTargetCount;
                    targets = _context.GetAbleToTargetProps(count);
                }

                var prefab = (useRocket, useSandglass) switch
                {
                    (true, true) => "VFX/Prefabs/Booster_Double.prefab",
                    (true, false) => "VFX/Prefabs/Booster_Rocket.prefab",
                    (false, true) => "VFX/Prefabs/Booster_time.prefab",
                    _ => string.Empty
                };

                if (!string.IsNullOrEmpty(prefab))
                {
                    var handle = Addressables.InstantiateAsync(prefab);
                    await handle.WaitUntilDone();
                    var comp = handle.Result.GetComponent<PreBoosterController>();
                    comp.Initialize(_context, targets);
                    await comp.WaitForAnimationEnd();
                    Object.Destroy(handle.Result);
                    handle.Release();
                }
            }
            #endregion

            Machine.AddNextState<FlowStateInGamePlay>();
        }

        public override void StateRunning(float dt)
        {

        }

        public override void StateEnd(bool isForced)
        {

        }
    }
}
