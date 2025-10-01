using System.Collections.Generic;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using UnityEngine;
using UnityEngine.AddressableAssets;
using WholeMart.InGame.Effect;
using WholeMart.InGame.Prop;
using WholeMart.InGame.State;
using WholeMart.InGame.UI;
using WholeMart.StateMachine;
using WholeMart.UI;

namespace WholeMart.InGame
{
    public enum InGameFailType
    {
        None,
        UserQuit,
        FullOfSlot,
        TimeOver,
    }

    public static class InGameSession
    {
        public static bool StartScene(InGameEnterInfo enterInfo)
        {
            if (enterInfo == null)
                return false;

            InGameSession.enterInfo = enterInfo;
            StartSceneInternal().Forget();
            return true;
        }

        private static InGameEnterInfo enterInfo;
        private static async Awaitable StartSceneInternal()
        {
            SceneTransition.Create<SceneTransition_Image>(SceneTransition_Image.LoadingImagePath);
            await SceneTransition.FadeInAsync();
            SceneLoading.GoToNextScene("InGame", new SceneLoadingEventReceiver(OnLoading, OnNextSceneLoaded), enterInfo);
        }

        private static async Awaitable OnLoading()
        {
            PropLoader.Instance.UnloadAllProps();
            var awaitable1 = PropLoader.Instance.LoadProps(enterInfo.StageInfo);
            var specialProps = new[]
            {
                PropType.Booster_Rocket, PropType.Booster_Time, PropType.Booster_Rocket_AD,
                PropType.Ticket_1, PropType.Ticket_2, PropType.Ticket_3, PropType.Ticket_4
            };
            var awaitable2 = PropLoader.Instance.LoadProps(specialProps);
            var awaitable3 = GameObjectPoolManager.PreloadPool<InGamePropMerger>(EffectAddress.InGamePropMerger);
            var awaitable4 = GameObjectPoolManager.PreloadPool<Transform>(EffectAddress.InGameWindBlower);
            var awaitable5 = GameObjectPoolManager.PreloadPool<UIEffectMoverFromWorld>(EffectAddress.InGameTimeObject);

            // 0.5초 고정대기
            await Awaitable.WaitForSecondsAsync(0.5f);

            await awaitable1;
            await awaitable2;
            await awaitable3;
            await awaitable4;
            await awaitable5;

            if (AdNetworkManager.Instance.IsUnlockInterstitialAd())
            {
                // PDManager.Data.Info.AddAdStagePlayCount();
                // PDManager.SaveImmediately();
            }

            //앱이벤트
            // LogManager.play_count();
        }
        
        private static void OnNextSceneLoaded()
        {
            LoadInGameEntities().Forget();
        }
        
        private static async Awaitable LoadInGameEntities()
        {
            var handle = Addressables.InstantiateAsync("Prefabs/Stage.prefab");
            var go = await handle.WaitUntilDone();
            var manager = go.GetComponent<InGameManager>();
            var context = go.GetComponent<InGameContext>();
            
            var inGameUI = SceneUILayerManager.Instance.GetUILayer<InGameMain>();
            
            context.Initialize(inGameUI, enterInfo);
            context.SendAppEventStageStart();

            // PopupManager.DestroyAll();
            inGameUI.Initialize(context);
            await SceneTransition.FadeOutAsync();

            ((IStateMachine)manager).AddNextState<FlowStateInGameStart>();
        }

        // public async Awaitable<bool> StartSceneFromSnapshot(InGameSnapshot snapshot)
        // {
        //     if (snapshot == null)
        //         return false;

            // if (!(Facade.CurrentScreenFadeInOut?.IsShown ?? false))
            // {
            //     Facade.CurrentScreenFadeInOut = Facade.ScreenFadeInOutLoading;
            //     Facade.CurrentScreenFadeInOut.FadeOut(Color.black);
            // }
            //
            // Facade.IsGameStart = true;
            // Facade.IsPrevClearGame = false;

            // SceneManager.SetActiveScene(SceneManager.GetSceneByName("Game"));
            // await LobbyManager.Inst.Hide();

            // EnterInfo 생성 (서버 호출 없이)
            // var stageInfo = Facade.Spec.StageInfo.Get(snapshot.stageId);
            // if (stageInfo == null)
            // {
            //     Debug.LogError($"[InGameManager] StartSceneFromSnapshot: invalid stage {snapshot.stageId}");
            //     Facade.CurrentScreenFadeInOut.FadeIn(Color.black);
            //     return false;
            // }

            // var enterInfo = new InGameEnterInfo
            // {
            //     StageInfo = stageInfo,
            //     Boosters = System.Array.Empty<eItem>(),
            //     IsAdBoost = false,
            //     CurrentStreakCount = 0,
            //     CurrentChallengeInfo = new InGameChallengeInfo
            //     {
            //         ChallengeId = snapshot.challenge.ChallengeId,
            //         PropType = snapshot.challenge.PropType,
            //         PropCount = snapshot.challenge.PropCount,
            //     },
            //     IsInfHeart = PDManager.Data?.Stage?.IsUseHeartInPlaying ?? false,
            // };

        //     SelectableBlockerManager.Instance.AddBlocker(this);
        //     // context.Initialize(enterInfo);
        //
        //     // 프리로드 (스테이지 프랍 + 특수 프랍)
        //     PropLoader.Instance.UnloadAllProps();
        //     var propTypes = snapshot.props.Select(x => x.type).Distinct().ToArray();
        //     var pre1 = PropLoader.Instance.LoadProps(propTypes);
        //     var pre2 = GameObjectPoolManager.PreloadPool<InGamePropMerger>(EffectAddress.InGamePropMerger);
        //     var pre3 = GameObjectPoolManager.PreloadPool<Transform>(EffectAddress.InGameWindBlower);
        //     var pre4 = GameObjectPoolManager.PreloadPool<UIEffectMoverFromWorld>(EffectAddress.InGameTimeObject);
        //
        //     await pre1; await pre2; await pre3; await pre4;
        //
        //     // 스냅샷을 먼저 적용(프랍 생성/배치 포함)한 뒤 UI 초기화
        //     await context.ApplySnapshot(snapshot);
        //     // PopupManager.DestroyAll();
        //     context.InitializeInGameUI();
        //     // 스냅샷 적용 후 슬롯 프랍이 모두 안정화될 때까지 대기
        //     await context.WaitUntilSlotsStable(0f, 5f);
        //     context.SetIsRestoringSnapshot(false);
        //     // Facade.CurrentScreenFadeInOut.FadeIn(Color.black);
        //
        //     // 안정화 후 바로 플레이 상태로 진입
        //     flowState = new FlowStateInGamePlay();
        //     flowState.StateSetup(this);
        //     flowState.StateInit(context);
        //     flowState.StateStart();
        //
        //     SoundManager.PlayInGameBGM();
        //     return true;
        // }

        public static void InGameClearProcess(InGameContext context)
        {
            var stageData = UserDataManager.Instance.GetStageData();
            stageData.TrySetClearedStage(context.EnterInfo.StageInfo.StageId);
            var milestoneData = UserDataManager.Instance.GetMileStoneData();
            milestoneData.AddPoint(context.TicketGatheredCount);
            var basicData = UserDataManager.Instance.GetBasicData();
            var stageId = context.EnterInfo.StageInfo.StageId;
            if (stageId >= SpecOptionDict.LockStageWinningStreak)
            {
                basicData.AddWinStreak();
            }
            var assetData = UserDataManager.Instance.GetAssetData();
            assetData.AddAsset(AssetType.LevelBoxPoint, 1);
            assetData.AddAsset(AssetType.StarBoxPoint, context.GetCurrentStarCount());
            LogProgressEvent(context.EnterInfo.StageInfo.StageId);
            void LogProgressEvent(int stageId)
            {
                switch (stageId)
                {
                    case 1: LogManager.progress(1); break;
                    case 3: LogManager.progress(2); break;
                    case 5: LogManager.progress(3); break;
                    case 7: LogManager.progress(4); break;
                    case 10: LogManager.progress(5); break;
                    case 15: LogManager.progress(6); break;
                    case 20: LogManager.progress(7); break;
                    case 30: LogManager.progress(8); break;
                    case 45: LogManager.progress(9); break;
                    case 60: LogManager.progress(10); break;
                    case 80: LogManager.progress(11); break;
                    case 100: LogManager.progress(12); break;
                }
            }
        }
        
        public static void InGameFailProcess(InGameContext context, InGameFailType failType)
        {
            var stageData = UserDataManager.Instance.GetStageData();
            stageData.FailStage();
            var basicData = UserDataManager.Instance.GetBasicData();
            basicData.ResetWinStreak();
            var stageId = context.EnterInfo.StageInfo.StageId;
            if (stageId >= SpecOptionDict.LockStageWinningStreak)
            {
                basicData.AddWinStreak();
            }
            
            if (!context.EnterInfo.IsInfHeart)
            {
                UserDataManager.Instance.GetAssetData().UseAsset(AssetType.Heart, 1);
            }
            context.SendAppEventStageEnd(failType);
        }
        
        public static async Awaitable EndScene(LobbyEnterInfo lobbyEnterInfo)
        {
            GameObjectPoolManager.Clear();
            SceneTransition.Create<SceneTransition_Image>(SceneTransition_Image.LoadingImagePath);
            await SceneTransition.FadeInAsync();
            
            
            SceneLoading.GoToNextScene("Lobby", null, lobbyEnterInfo);

            // Facade.CurrentScreenFadeInOut = Facade.ScreenFadeInOutLoading;
            // Facade.CurrentScreenFadeInOut.FadeOut(Color.black, () =>
            // {
            //     //인터스티셜 광고 시도
            //     AdNetworkManager.Inst.TryShowInterstitialAd("StageExit");
            //
            //     Facade.IsGameStart = false;
            //     flowState.StateEnd(true);
            //     flowState = null;
            //     env.Deactivate();
            //     context.Reset();
            //     nextStates.Clear();
            //
            //     //배속 초기화
            //     TimeSystem.Inst.SetTimeScaleDefaultAll();
            //
            //     //다이나믹 밸런스 갱신
            //     DynamicBalanceManager.Inst.UpdateBalance();
            //
            //     //레드닷 갱신
            //     RedDotManager.Inst.AddRequest(eRedDotFlag.ALL);
            //
            //     //상품 언락 조건 체크
            //     ShopUnlockManager.Inst.CheckAll();
            //
            //     //메모리 초기화
            //     Utils.CleanUpMemory().Forget();
            //
            //     LobbyManager.Inst.Show();
            // });
        }

        public static async Awaitable RestartScene(InGameEnterInfo enterInfo)
        {
            GameObjectPoolManager.Clear();
            InGameSession.enterInfo = enterInfo;
            StartSceneInternal().Forget();
        }

        public enum MakeResult
        {
            Success,
            NotEnoughHeart,
            NotEnoughPreBooster1,
            NotEnoughPreBooster2,
        }
        public static MakeResult MakeInGameEnterInfo(Dictionary<AssetType, int> boosterList, out InGameEnterInfo enterInfo)
        {
            enterInfo = null;
            var assetData = UserDataManager.Instance.GetAssetData();
            if (boosterList != null)
            {
                foreach (var kv in boosterList)
                {
                    if (kv.Value != 1)
                        continue;

                    if (!assetData.CanUseAsset(kv.Key, 1))
                        return MakeResult.NotEnoughPreBooster1 + (int)kv.Key - (int)AssetType.PreBooster1;
                }
            }

            var isInfHeart = TimerManager.Instance.IsRunning(TimerType.InfiniteHeartTimer);
            if (!isInfHeart)
            {
                if (!assetData.CanUseAsset(AssetType.Heart, 1))
                    return MakeResult.NotEnoughHeart;
            }
            
            if (boosterList != null)
            {
                foreach (var kv in boosterList)
                {
                    if (kv.Value != 1)
                        continue;
                    
                    assetData.UseAsset(kv.Key, 1);
                }
            }
            if (!isInfHeart)
            {
                assetData.UseAsset(AssetType.Heart, 1);
                // var heart = assetData.GetAssetAmount(AssetType.Heart);
                // if (heart < TimeContentManager.Instance.GetHeartMaxAmount())
                // {
                //     TimerManager.Instance.StartTimer(TimerType.HeartTimer, TimeContentManager.Instance.GetHeartRegenTime());
                // }
            }
            
            var stageData = UserDataManager.Instance.GetStageData();
            InGameChallengeInfo challengeInfo = default;
            var mileStoneData = UserDataManager.Instance.GetMileStoneData();
            var isUnlocked = SpecOptionDict.MileStoneUnlockStage <= stageData.NextStage;
            if (isUnlocked && mileStoneData.Season != 0)
            {
                var spec = SpecDataManager.Instance.SpecChallengeObject.Get(mileStoneData.Season);
                challengeInfo = new InGameChallengeInfo
                {
                    ChallengeId = mileStoneData.Season,
                    PropType = spec.prop_type,
                    PropCount = Random.Range(2, 5),
                };
            }

            stageData.StartPlaying(!isInfHeart);
            
            // var isAdBoost = Facade.IsAdBoost;
            // Facade.IsAdBoost = false;
            
            
            IStageInfo stageInfo = SpecDataManager.Instance.SpecStageInfo.Get(stageData.NextStage);
            // if (ABTestWrapper.Inst.GetGroup() == ABTestGroup.A)
            // {
            // stageInfo = Facade.Spec.StageInfo_A.Get(Facade.stage);
            // }
            // else if (ABTestWrapper.Inst.GetGroup() == ABTestGroup.B)
            // {
            // stageInfo = Facade.Spec.StageInfo_B.Get(Facade.stage);
            // }
            // else if (ABTestWrapper.Inst.GetGroup() == ABTestGroup.C)
            // {
            // stageInfo = Facade.Spec.StageInfo_C.Get(Facade.stage);
            // }
            var basicData = UserDataManager.Instance.GetBasicData();
            enterInfo = new InGameEnterInfo
            {
                StageInfo = stageInfo,
                Boosters = boosterList,
                IsAdBoost = false,
                CurrentStreakCount = basicData.WinStreak,
                CurrentChallengeInfo = challengeInfo,
                IsInfHeart = isInfHeart,
            };
            return MakeResult.Success;
        }

    }
}
