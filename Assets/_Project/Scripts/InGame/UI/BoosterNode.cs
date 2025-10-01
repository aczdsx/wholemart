using System;
using System.Collections.Generic;
using System.Threading;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using WholeMart.Common;
using WholeMart.InGame.Effect;
using WholeMart.InGame.Prop;
using WholeMart.InGame.Touch;

namespace WholeMart.InGame.UI
{
    public class BoosterNode : MonoBehaviour, ITouchListener
    {
        [SerializeField] private Animator animator;
        [SerializeField] private AnimationEventHandler animationEventHandler;
        [SerializeField] private Transform launchEffectTransform;
        [SerializeField] private AssetType assetType;
        [SerializeField] private AssetReferenceT<GameObject>[] effectPrefabs;
        [SerializeField] private GameObject fingerArrow;

        [SerializeField] private Collider compActive;
        [SerializeField] private GameObject goActive;
        [SerializeField] private GameObject goLock;
        [SerializeField] private GameObject goAmount;
        [SerializeField] private GameObject goAdd;
        [SerializeField] private TMP_Text txtAmount;
        [SerializeField] private TMP_Text txtLock;
        [SerializeField] private GameObject goFree;

        private InGameContext context;
        private bool isEffectRunning = false;
        private bool isAnimationRunning = false;
        private bool isLaunchAnimationRunning = false;
        private AsyncOperationHandle<GameObject>[] preloadedEffects;
        CancellationTokenSource cts;

        private void Awake()
        {
            TouchManager.AddTouchable(this);
            animationEventHandler.OnEvent += AnimationCallback;
            UserAssetDataContainer.OnAssetDataChanged += OnItemChanged;
        }

        private void OnDestroy()
        {
            TouchManager.RemoveTouchable(this);
            animationEventHandler.OnEvent -= AnimationCallback;
            UserAssetDataContainer.OnAssetDataChanged -= OnItemChanged;
            UnloadPreloadEffect();
        }

        public void Initialize(InGameContext context)
        {
            this.context = context;
            cts = new CancellationTokenSource();
            UpdateView();
            PreloadEffect().Forget();
        }

        private void UpdateView()
        {
            OnItemChanged(assetType);

            int unlockStage = GetUnlockStage();
            var stageId = context.EnterInfo.StageInfo.StageId;

            compActive.enabled = stageId >= unlockStage;
            goLock.SetActive(stageId < unlockStage);
            txtLock.text = $"Lv.{unlockStage}";
        }

        private void OnItemChanged(AssetType changedType)
        {
            if (changedType != assetType)
                return;
            
            int unlockStage = GetUnlockStage();
            var stageId = context.EnterInfo.StageInfo.StageId;
            bool isFree = IsFree();
            var amount = UserDataManager.Instance.GetAssetData().GetAssetAmount(assetType);

            goAmount.SetActive(!isFree && stageId >= unlockStage && amount > 0);
            goAdd.SetActive(!isFree && stageId >= unlockStage && amount == 0);
            goFree.SetActive(isFree);
            txtAmount.text = amount.ToString();
        }

        private bool IsFree() => GetUnlockStage() == context.EnterInfo.StageInfo.StageId;
        private int GetUnlockStage()
        {
            switch (assetType)
            {
                case AssetType.InGameItem1: return SpecOptionDict.UnlockVacuum;
                case AssetType.InGameItem2: return SpecOptionDict.UnlockSpring;
                case AssetType.InGameItem3: return SpecOptionDict.UnlockFan;
                case AssetType.InGameItem4: return SpecOptionDict.UnlockIceGun;
            }

            return 0;
        }

        public void Reset()
        {
            context = null;
            isEffectRunning = false;
            isAnimationRunning = false;
            cts.Cancel();
            UnloadPreloadEffect();
        }

        private async Awaitable PreloadEffect()
        {
            switch (assetType)
            {
                case AssetType.InGameItem4:
                {
                    preloadedEffects = new AsyncOperationHandle<GameObject>[1];
                    preloadedEffects[0] = effectPrefabs[0].InstantiateAsync(context.InGameMain.InGameUICanvas.transform);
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

        public string ListenerName => "BoosterNode_" + assetType;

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

            var assetData = UserDataManager.Instance.GetAssetData();
            if (assetData.GetAssetAmount(assetType) <= 0)
            {
                SceneUILayerManager.Instance.PushUILayerAsync<PopupBoosterBuy>(assetType).Forget();
                return;
            }

            if (!CanUseBooster())
                return;

            HapticPatternsHelper.PlaySoftHaptic();
            
            //아이템 사용
            if (IsFree() || assetData.UseAsset(assetType, 1))
            {
                // var itemUseCount = context.GetTotalItemUseCount();
                // itemUseCount += 1;
        
                //직접 앱이벤트 전송
                // InventoryUtils.SendItemAppEventSpent(Type, 1, "StageBoostUse", $"Stage_{Facade.stage.Value}", eItemAppEventType.INGAME_ITEM, itemUseSequence);
            
                isEffectRunning = true;
                SoundManager.PlaySFX("sfx_ingame_item_use");
                switch (assetType)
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
                context.EventPublisher.BoosterUsedSubject.OnNext(assetType);
            }
        }

        public async Awaitable RunLaunchAnimation()
        {
            if (animator == null)
                return;

            isAnimationRunning = true;
            isLaunchAnimationRunning = true;
            animator.Play(GetAnimationName(assetType));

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
            if (assetType == AssetType.InGameItem1)
            {
                return context.GetMissionProps(vacuumedProps);
            }
            if (assetType == AssetType.InGameItem2)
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
            var handleBulletEffect = effectPrefabs[1].InstantiateAsync(context.InGameMain.InGameUICanvas.transform);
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
