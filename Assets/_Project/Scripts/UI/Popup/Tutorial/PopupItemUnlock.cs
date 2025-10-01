using RabbitDog;
using RabbitDog.UIManagements;
using TMPro;
using UnityEngine;

namespace WholeMart.UI
{
    [RegisterUILayer(UILayerType.Popup, UILayerAddressConstants.PopupItemUnlock)]
    public class PopupItemUnlock : UILayer
    {
        [SerializeField] private ImageFromAtlas icon;
        [SerializeField] private TMP_Text itemDesc1;
        [SerializeField] private TMP_Text itemDesc2;

        private AssetType assetType;

        protected override void OnPreEnter(object param)
        {
            base.OnPreEnter(param);
            assetType = (AssetType)param;
            icon.SetSprite(assetType.GetSpriteName());
            if (itemDesc1)
                itemDesc1.text = LocalizationManager.Instance.GetString("Popup_ItemUnlock_Desc1",
                    assetType.GetLocalizedName());
            if (itemDesc2)
                itemDesc2.text = LocalizationManager.Instance.GetString($"Asset_Desc_{assetType}");
        }

        // private async Awaitable CreateTrailVfx(Transform targetTrans)
        // {
        //     if (!targetTrans)
        //         return;
        //     var eff = VfxResourceHolder.Instance.Get<CurrencyTrailVfxObject>("item_unlock_trail");
        //     if (!eff)
        //         return;
        //     
        //     eff.transform.SetParentEx(UIRoot.Instance.ForwardCanvas);
        //
        //     var worldCamera = Camera.main;
        //     var uiCamera = worldCamera.GetUniversalAdditionalCameraData().cameraStack[0];
        //
        //     var startPos = UIRoot.Instance.ForwardCanvas.InverseTransformPoint(itemAssetComp.transform.position);
        //     eff.transform.localPosition = startPos;
        //
        //     var sp = uiCamera.WorldToScreenPoint(targetTrans.position);
        //     RectTransformUtility.ScreenPointToWorldPointInRectangle(UIRoot.Instance.ForwardCanvas as RectTransform, sp,
        //         null, out var endPos);
        //     var effTarget = KaisaQBezierMovement.Create(eff.transform.position, endPos, 0.5f, 1f, 10);
        //     await eff.Play(effTarget.transform, assetType, null, false);
        // }

        // private void CreateGetVfx(Transform targetTrans)
        // {
        //     if (!targetTrans)
        //         return;
        //     
        //     var eff = VfxResourceHolder.Instance.Get<ParticleVfxObject>("item_unlock_get");
        //     if (!eff)
        //         return;
        //     
        //     eff.transform.parent = UIRoot.Instance.ForwardCanvas;
        //     var parent = UIRoot.Instance.ForwardCanvas.GetComponent<Canvas>();
        //     if (targetTrans.IsChildOf(parent.transform))
        //     {
        //         _ = eff.Play(targetTrans.position);
        //     }
        //     else
        //     {
        //         var worldCamera = Camera.main;
        //         var uiCamera = worldCamera.GetUniversalAdditionalCameraData().cameraStack[0];
        //
        //         var sp = uiCamera.WorldToScreenPoint(targetTrans.position);
        //         RectTransformUtility.ScreenPointToWorldPointInRectangle(UIRoot.Instance.ForwardCanvas as RectTransform, sp,
        //             null, out var endPos);
        //         _ = eff.Play(endPos);
        //     }
        // }
        
        public void OnClickClaim()
        {
            CloseThisUILayer();
            // _ = PlayUnlockSequence();
        }

        // private async Awaitable PlayUnlockSequence()
        // {
        //     // 일단 현재 팝업 안보이게 해야 하고
        //     PlayCloseAnimation();
        //     
        //     // 터치 락 걸고
        //     UIRoot.Instance.ActiveTransparentLoadingUI = true;
        //
        //     // 목표가 어디인가
        //     var itemFeature = MatchManager.Instance.GetFeature<ItemFeature>();
        //     var targetTrans = itemFeature.GetItemTransform(assetType.ToItemType());
        //
        //     // Trail 연출 끝날 때 까지 대기
        //     await CreateTrailVfx(targetTrans);
        //
        //     // 도착하면 Get연출과 함께 change event 쏘고
        //     CreateGetVfx(targetTrans as RectTransform);
        //     UserDataManager.Instance.GetUserData<IUserAssetData>()?.FireChangeEvent(assetType);
        //
        //     // 터치 락 풀고
        //     UIRoot.Instance.ActiveTransparentLoadingUI = false;
        //
        //     // 닫자
        //     Close();
        // }
    }
}