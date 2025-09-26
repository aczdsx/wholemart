using RabbitDog.UIManagements;
using RabbitDog.Utility;
using TMPro;
using UnityEngine;
using WholeMart.InGame;

namespace WholeMart.UI
{
    public class LobbyPage_Home : LobbyPageBase
    {
        [SerializeField] private SimpleSwapper[] goMileStoneBoosts;
        [SerializeField] private TMP_Text txtBileStoneBoostTime;
        [SerializeField] private LobbyPreview preview;

        private Cart cart;
        
        public override void OnEnter()
        {
            base.OnEnter();
            if (cart == null)
            {
                cart = lobbyMain.LobbyEnvironmentRoot.Cart;
                preview.SetCamera(lobbyMain.LobbyEnvironmentRoot.CartCamera);
            }
            UpdateView(lobbyMain.LobbyEnterInfo, UserDataManager.Instance.GetStageData().NextStage);

            lobbyMain.TopPanelBar.AttachTo(CachedTr);
            TopPanelSingleUseHelper.Instance.GetPanel(TopPanelType.Heart).gameObject.SetActive(true);
        }
        
        public void UpdateView(LobbyEnterInfo enterInfo, int stage)
        {
            cart.SetLevel(enterInfo?.enterState == LobbyEnterInfo.EnterState.Win ? stage - 1 : stage);
            goMileStoneBoosts.Swap(TimerManager.Instance.IsRunning(TimerType.MultiplierMilestone) ? SimpleSwapType.Custom_1 : SimpleSwapType.Custom_0);
        }

        public void OnClickPlay()
        {
            var nextStage = UserDataManager.Instance.GetStageData().NextStage;
            var minStage = Mathf.Min(SpecOptionDict.LockBoostSizeUp, SpecOptionDict.LockBoostTimeUp);
            if (nextStage < minStage)
            {
                var result = InGameSession.MakeInGameEnterInfo(null, out var enterInfo);
                if (result == InGameSession.MakeResult.NotEnoughHeart)
                {
                    SceneUILayerManager.Instance.PushUILayerAsync<PopupHeartBuy>().Forget();
                    return;
                }

                InGameSession.StartScene(enterInfo);
            }
            else
            {
                SceneUILayerManager.Instance.PushUILayerAsync<PopupLobbyStart>().Forget();
            }
        }

         public void OnClickSetting()
         {
             SceneUILayerManager.Instance.PushUILayerAsync<PopupSetting>();
         }
         
         public void OnCartTouched()
         {
             cart.OnCartTouched();
         }
    }
}
// public class UILobbyHome : MonoBehaviour
// {
//     #region public
//
//     internal void Show()
//     {
//     }
//
//
//     public IEnumerator StartNextStageCoroutine()
//     {
// #if WHOLE_MART
//         UpdateView(Facade.stage - 1);
//         yield return cart.RunClearAnimationAsync().AsYieldInstruction();
// #else
//         IsSequencing = true;
//
//         yield return new WaitForEndOfFrame();
//
//         //스파인 초기화
//         spineTruck.Clear();
//         spineTruck.Initialize(true);
//         spineTruck.AnimationState.SetAnimation(0, "Idle", true);
//         spineRabbit.Clear();
//         spineRabbit.Initialize(true);
//         spineRabbit.AnimationState.SetAnimation(0, "Idle", true);
//         boneFollower.Initialize();
//         ResetTruckListener();
//         ResetRabbitListener();
//
//         //과거 상태로 레벨 변경
//         UpdateView(Facade.stage - 1);
//         UpdateButtons(Facade.stage - 1);
//
//         yield return new WaitForSeconds(1f);
//
//         //아이템 드롭 스프라이트 생성
// #if WHOLE_MART
//         var prevLevel = SpecDataManager.Inst.StageInfo.Get(Facade.stage - 1);
// #else
//         var prevLevel = Facade.LevelDB.GetLevel(Facade.stage - 1);
// #endif
//         var sprites = new List<Sprite>();
//         WaitForSeconds delay;
//
//         if (prevLevel.themeId == eLevelTheme.Gold)
//         {
//             yield return Facade.PropDB.PreloadProps(new string[] { Facade.COIN_MAP_IDENTITY_PROP_ID }).AsYieldInstruction();
//
//             var sprite = ResourceManager.GetPropSprite(Facade.COIN_MAP_IDENTITY_PROP_ID);
//             for (int iter = 0; iter < 20; iter++)
//             {
//                 sprites.Add(sprite);
//             }
//             delay = new WaitForSeconds(0.02f);
//         }
//         else
//         {
//             var pids = prevLevel.mission.Select(x => x.pId).ToArray();
//             yield return Facade.PropDB.PreloadProps(pids).AsYieldInstruction();
//
//             for (int iter = 0; iter < 20; iter++)
//             {
//                 var pickedMission = Utils.RandomPick(prevLevel.mission);
//                 var sprite = ResourceManager.GetPropSprite(pickedMission.pId);
//                 sprites.Add(sprite);
//             }
//             delay = new WaitForSeconds(0.02f);
//         }
//
//         //스파인 애니메이션
//         spinePipeBack.AnimationState.SetAnimation(0, "Drop", false);
//         spinePipeFront.AnimationState.SetAnimation(0, "Drop", false);
//         spineTruck.AnimationState.SetAnimation(0, "Drop", false);
//         spineTruck.AnimationState.Complete += OnCompleteDropTruck;
//         spineRabbit.AnimationState.SetAnimation(0, "Drop", false);
//         spineRabbit.AnimationState.Complete += OnCompleteDropRabbit;
//
//         SoundManager.PlayLobbySFX("sfx_truck_go");
//
//         //아이템 드롭
//         foreach (var sprite in sprites)
//         {
//             var startPos = rtDropStart.anchoredPosition + Vector2.right * UnityEngine.Random.Range(-60, 60);
//             var endPos = new Vector2(startPos.x + UnityEngine.Random.Range(-30, 30), rtDropEnd.anchoredPosition.y);
//             var drop = UIFxManager.Spawn(ePoolUi.LobbyNextStageDropObject).GetComponent<LobbyNextStageDropObject>();
//             drop.transform.SetParent(rtDropRoot.transform);
//             drop.SetSprite(sprite);
//             drop.DropAndDespawn(startPos, endPos);
//
//             // yield return delay;
//         }
//
//         //딜레이
//         yield return new WaitForSeconds(1f);
//
//         IsSequencing = false;
// #endif
//     }
//
//     public void ActivatePlayPointer()
//     {
//         goPlayPointer.SetActiveGo(true);
//     }
//
//     #endregion
//
//
//     #region protected
//
//     #endregion
//
//
//     #region private
//
//     private void UpdateTimer()
//     {
//         var periodicData = PDManager.Data.Periodic.GetData((int) eTimeBoostType.MULT_MILESTONE, ePeriodicKey.TIMEBOOST);
//         if (periodicData == null)
//         {
//             txtBileStoneBoostTime.text = string.Empty;
//         }
//         else
//         {
//             txtBileStoneBoostTime.text = periodicData.LeftTimeString;
//         }
//     }
//
// #if !WHOLE_MART
//     private void ResetTruckListener()
//     {
//         spineTruck.AnimationState.Complete -= OnTruckInComplete;
//         spineTruck.AnimationState.Complete -= StartSpineTruck;
//         spineTruck.AnimationState.Complete -= OnCompleteDropTruck;
//     }
//
//     private void ResetRabbitListener()
//     {
//         spineRabbit.AnimationState.Complete -= StartSpineRabbit;
//         spineRabbit.AnimationState.Complete -= OnCompleteDropRabbit;
//     }
//
//     private async void OnCompleteDropTruck(Spine.TrackEntry track)
//     {
//         spineTruck.Clear();
//         spineTruck.Initialize(true);
//         UpdateView(Facade.stage);
//         ResetTruckListener();
//         boneFollower.Initialize();
//         spineTruck.AnimationState.ClearTrack(0);
//         spineTruck.AnimationState.SetAnimation(0, "In", false);
//         spineTruck.AnimationState.Complete += OnTruckInComplete;
//
//         spineTruck.color = Color.clear;
//         boneFollower.GetComponent<CanvasGroup>().alpha = 0;
//
//         await UniTask.WaitForEndOfFrame();
//         await UniTask.WaitForEndOfFrame();
//
//         spineTruck.color = Color.white;
//         boneFollower.GetComponent<CanvasGroup>().alpha = 1;
//     }
//
//     private void OnTruckInComplete(Spine.TrackEntry track)
//     {
//         StartSpineTruck(track);
//         UpdateButtons(Facade.stage);
//
//         goBtnRoot.GetComponent<Animator>().SetTrigger("BounceBig");
//     }
//
//     private void OnCompleteDropRabbit(Spine.TrackEntry track)
//     {
//         ResetRabbitListener();
//         spineRabbit.AnimationState.ClearTrack(0);
//         spineRabbit.AnimationState.SetAnimation(0, "In", false);
//         spineRabbit.AnimationState.Complete += StartSpineRabbit;
//     }
//
//     private void StartSpineTruck(Spine.TrackEntry track)
//     {
//         ResetTruckListener();
//         var randNum = UnityEngine.Random.Range(0, 10000);
//         if (randNum < 6000)
//         {
//             spineTruck.AnimationState.SetAnimation(0, "Idle", true);
//             spineTruck.AnimationState.Complete += StartSpineTruck;
//         }
//         else
//         {
//             spineTruck.AnimationState.SetAnimation(0, "Idle2", true);
//             spineTruck.AnimationState.Complete += StartSpineTruck;
//         }
//     }
//
//     private void StartSpineRabbit(Spine.TrackEntry track)
//     {
//         ResetRabbitListener();
//         var randNum = UnityEngine.Random.Range(0, 10000);
//         if (randNum < 6000)
//         {
//             spineRabbit.AnimationState.SetAnimation(0, "Idle", true);
//             spineRabbit.AnimationState.Complete += StartSpineRabbit;
//         }
//         else
//         {
//             spineRabbit.AnimationState.SetAnimation(0, "Idle2", true);
//             spineRabbit.AnimationState.Complete += StartSpineRabbit;
//         }
//     }
// #endif
//     #endregion
//
//
//     #region lifecycle
//
//     private void OnEnable()
//     {
//         ItemSystem.AddListener(eItem.HEART, OnUpdateButtons);
//         TimeContentManager.Inst.OnTimeBoostChanged.AddListener(OnUpdateButtons);
//         TimeSystem.Inst.OnQuarterSecond.AddListener(UpdateTimer);
//
//         goPlayPointer.SetActiveGo(false);
//     }
//
//     private void OnDisable()
//     {
//         ItemSystem.RemoveListener(eItem.HEART, OnUpdateButtons);
//         TimeContentManager.Inst.OnTimeBoostChanged.RemoveListener(OnUpdateButtons);
//         TimeSystem.Inst.OnQuarterSecond.RemoveListener(UpdateTimer);
//     }
//
//     #endregion
// }
