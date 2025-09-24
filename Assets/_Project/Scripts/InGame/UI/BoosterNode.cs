using System;
using System.Collections.Generic;
using System.Threading;
using RabbitDog.Utility;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using WholeMart.Common;
using WholeMart.InGame.Effects;
using WholeMart.InGame.Prop;
using WholeMart.InGame.Touch;

namespace WholeMart.InGame.UI
{
    public class BoosterNode : MonoBehaviour, ITouchListener
    {
        [SerializeField] private Animator animator;
        [SerializeField] private AnimationEventHandler animationEventHandler;
        [SerializeField] private Transform launchEffectTransform;
        // [SerializeField] private UISlotBattleItem uiSlotBattleItem;
        [SerializeField] private AssetType itemType;
        [SerializeField] private AssetReferenceT<GameObject>[] effectPrefabs;
        [SerializeField] private GameObject fingerArrow;

        private InGameContext context;
        private bool isEffectRunning = false;
        private bool isAnimationRunning = false;
        private bool isLaunchAnimationRunning = false;
        private AsyncOperationHandle<GameObject>[] preloadedEffects;
        CancellationTokenSource cts;

        public void Initialize(InGameContext context)
        {
            this.context = context;
            TouchManager.AddTouchable(this);
            // uiSlotBattleItem.Init(itemType);
            // uiSlotBattleItem.OnClicked.AddListener(RunClickBooster);
            animationEventHandler.OnEvent += AnimationCallback;
            cts = new CancellationTokenSource();
            PreloadEffect().Forget();
        }

        public void Reset()
        {
            if (itemType == AssetType.InGameItem4)
                context.StopFreezeTimer();
            context = null;
            isEffectRunning = false;
            isAnimationRunning = false;
            TouchManager.RemoveTouchable(this);
            // uiSlotBattleItem.Clear();
            // uiSlotBattleItem.OnClicked.RemoveListener(RunClickBooster);
            animationEventHandler.OnEvent -= AnimationCallback;
            cts.Cancel();
            UnloadPreloadEffect();
        }

        private async Awaitable PreloadEffect()
        {
            switch (itemType)
            {
                case AssetType.InGameItem4:
                {
                    preloadedEffects = new AsyncOperationHandle<GameObject>[1];
                    preloadedEffects[0] = effectPrefabs[0].InstantiateAsync(context.InGameUI.InGameUICanvas.transform);
                    await preloadedEffects[0].WaitUntilDone();
                }
                    break;
                default:
                    return;
            }
        }

        private void UnloadPreloadEffect()
        {
            if (preloadedEffects == null)
                return;

            foreach (var handle in preloadedEffects)
            {
                if (handle.IsValid())
                {
                    Destroy(handle.Result);
                    Addressables.Release(handle);
                }
            }
            preloadedEffects = null;
        }

        public string ListenerName => "BoosterNode_" /*+ AssetType*/;

        public int TouchPriority => 0;

        bool isTouching = false;

        public bool TouchBegan(Vector3 touchPos)
        {
            isTouching = true;
            return true;
        }

        public bool TouchMoved(Vector3 startTouchPos, Vector3 touchPos, Vector3 deltaPos)
        {
            if (!isTouching)
            {
                return false;
            }

            if (Vector2.Distance(startTouchPos, touchPos) > TouchManager.GetDragThreshold(0.5f))
            {
                isTouching = false;
                return false;
            }

            return true;
        }

        public bool TouchEnded(Vector3 startTouchPos, Vector3 touchPos)
        {
            if (!isTouching)
            {
                return false;
            }

            isTouching = false;
            ProcessClickBooster();

            return true;
        }

        public void TouchCanceled()
        {
            isTouching = false;
        }

        private void ProcessClickBooster()
        {
            if (isAnimationRunning || isEffectRunning)
                return;

            // if (ItemSystem.GetAmount(itemType) <= 0)
            // {
            //     //부스터 구매 팝업
            //     switch (itemType)
            //     {
            //         case eItem.ITEM_SMALLIZE: PopupManager.Show(ePopupType.LOBBY_BOOSTER_BUY).ContinueWith(x => x.CastObj<PopupBoosterBuy>().SetData("INGAME_BOOST_SMALLIZE")); break;
            //         case eItem.ITEM_NAVIGATION: PopupManager.Show(ePopupType.LOBBY_BOOSTER_BUY).ContinueWith(x => x.CastObj<PopupBoosterBuy>().SetData("INGAME_BOOST_NAVIGATION")); break;
            //         case eItem.ITEM_STOPWATCH: PopupManager.Show(ePopupType.LOBBY_BOOSTER_BUY).ContinueWith(x => x.CastObj<PopupBoosterBuy>().SetData("INGAME_BOOST_STOPWATCH")); break;
            //         case eItem.ITEM_SPEEDUP: PopupManager.Show(ePopupType.LOBBY_BOOSTER_BUY).ContinueWith(x => x.CastObj<PopupBoosterBuy>().SetData("INGAME_BOOST_SPEEDUP")); break;
            //     }
            // }

            if (!CanUseBooster())
                return;

            HapticPatternsHelper.PlaySoftHaptic();
            // uiSlotBattleItem.OnClick();
        }

        private void RunClickBooster()
        {
            isEffectRunning = true;
            SoundManager.PlaySFX("sfx_ingame_item_use");
            switch (itemType)
            {
                case AssetType.InGameItem1:
                    SoundManager.PlaySFX("sfx_ingame_item_vacuum");
                    VacuumProps().Forget();
                    break;
                case AssetType.InGameItem2:
                    SoundManager.PlaySFX("sfx_ingame_item_spring");
                    PopSlottedProp().Forget();
                    break;
                case AssetType.InGameItem3:
                    SoundManager.PlaySFX("sfx_ingame_item_fan");
                    ShuffleProps().Forget();
                    break;
                case AssetType.InGameItem4:
                    SoundManager.PlaySFX("sfx_ingame_item_gun");
                    FreezeTimer(cts.Token).Forget();
                    break;
            }
            context.EventPublisher.BoosterUsedSubject.OnNext(itemType);
        }

        public async Awaitable RunLaunchAnimation()
        {
            if (animator == null)
                return;

            isAnimationRunning = true;
            isLaunchAnimationRunning = true;
            animator.Play(GetAnimationName(itemType));

            while (isLaunchAnimationRunning)
            {
                await Awaitable.NextFrameAsync();
            }
        }

        private void AnimationCallback(string eventName)
        {
            if (eventName == "OnFire")
            {
                isLaunchAnimationRunning = false;
            }
            else if (eventName == "OnEnd")
            {
                isAnimationRunning = false;
            }
        }

        private static string GetAnimationName(AssetType itemType)
        {
            switch (itemType)
            {
                case AssetType.InGameItem1:
                    return "Item_vcm_launch";
                case AssetType.InGameItem2:
                    return "Item_revert_launch";
                case AssetType.InGameItem3:
                    return "Item_wind_launch";
                case AssetType.InGameItem4:
                    return "Item_ice_launch";
                default:
                    throw new ArgumentOutOfRangeException(nameof(itemType), itemType, null);
            }
        }

        private bool CanUseBooster()
        {
            if (itemType == AssetType.InGameItem1)
            {
                return context.GetMissionProps(vacuumedProps);
            }
            if (itemType == AssetType.InGameItem2)
            {
                var canPop = context.SlotController.IsAbleToPopLastSlottedProp();
                // if (!canPop)
                //     PopupManager.Inst.ShowToast("Toast_Spring_Slot_Empty".Localize());
                return canPop;
            }
            return true;
        }

        private List<InGameNormalProp> vacuumedProps = new ();
        private async Awaitable VacuumProps()
        {
            var token = cts.Token;
            for (var i = 0; i < vacuumedProps.Count; i++)
            {
                vacuumedProps[i].TargetedByItem();
            }

            var handle = effectPrefabs[0].InstantiateAsync(launchEffectTransform.position, Quaternion.identity);
            handle.Completed += op => op.Result.SetActive(false);
            await RunLaunchAnimation();
            await handle.WaitUntilDone();
            if (token.IsCancellationRequested)
            {
                handle.Release();
                return;
            }
            handle.Result.SetActive(true);
            handle.Result.transform.position = launchEffectTransform.position;
            for (var i = 0; i < vacuumedProps.Count; i++)
            {
                if (!vacuumedProps[i].IsInField)
                {
                    context.SlotController.RemovePropFromSlot(vacuumedProps[i]);
                }
                vacuumedProps[i].RemoveFromVacuum(launchEffectTransform.position);
                await Awaitable.WaitForSecondsAsync(0.25f);
                if (token.IsCancellationRequested)
                {
                    handle.Release();
                    return;
                }
            }
            await Awaitable.WaitForSecondsAsync(1f);
            Destroy(handle.Result);
            handle.Release();
            isEffectRunning = false;
        }

        private async Awaitable PopSlottedProp()
        {
            var token = cts.Token;
            var prop = context.SlotController.PopLastSlottedProp();
            prop.transform.SetParent(launchEffectTransform);
            prop.transform.localPosition = Vector3.zero;
            prop.transform.rotation = Quaternion.identity;
            await RunLaunchAnimation();
            if (token.IsCancellationRequested)
            {
                return;
            }
            await prop.PopFromSlot(token);
            isEffectRunning = false;
        }

        private async Awaitable ShuffleProps()
        {
            var token = cts.Token;
            var handle = effectPrefabs[0].InstantiateAsync();
            handle.Completed += op => op.Result.SetActive(false);
            await RunLaunchAnimation();
            await handle.WaitUntilDone();
            if (token.IsCancellationRequested)
            {
                Destroy(handle.Result);
                handle.Release();
                return;
            }
            handle.Result.SetActive(true);
            await Awaitable.WaitForSecondsAsync(2f);
            Destroy(handle.Result);
            handle.Release();
            isEffectRunning = false;
        }

        private async Awaitable FreezeTimer(CancellationToken cancellationToken)
        {
            var freezeEffect = preloadedEffects[0].Result.GetComponent<FreezeEffect>();
            var isAlreadyFreezing = freezeEffect.IsFreezing;
            if (!isAlreadyFreezing)
                context.StartFreezeTimer();

            freezeEffect.AddTime(SpecOptionDict.InGameFreezeDuration);
            var handleBulletEffect = effectPrefabs[1].InstantiateAsync(context.InGameUI.InGameUICanvas.transform);
            var launchAnimation = RunLaunchAnimation();
            await handleBulletEffect.WaitUntilDone();
            handleBulletEffect.Result.SetActive(false);
            await launchAnimation;
            if (cancellationToken.IsCancellationRequested)
            {
                Destroy(handleBulletEffect.Result);
                handleBulletEffect.Release();
                return;
            }
            freezeEffect.SetBullet(handleBulletEffect);
            await freezeEffect.RunEffect(context, launchEffectTransform);
            isEffectRunning = false;
            if (!isAlreadyFreezing)
            {
                while (freezeEffect.IsFreezing)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        return;
                    }
                    freezeEffect.OnUpdate(Time.deltaTime);
                    await Awaitable.NextFrameAsync();
                }

                context.StopFreezeTimer();
            }
        }

        public void ShowFingerArrow(bool isShow)
        {
            if (fingerArrow != null)
                fingerArrow.SetActive(isShow);
        }
    }
}
