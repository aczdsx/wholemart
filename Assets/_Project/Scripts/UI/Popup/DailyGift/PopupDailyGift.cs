using CookApps.Inspector;
using DG.Tweening;
using RabbitDog.UIManagements;
using UnityEngine;
using WholeMart.Common;

namespace WholeMart.UI
{
    [RegisterUILayer(UILayerType.Popup, UILayerAddressConstants.PopupDailyGift)]
    public class PopupDailyGift : UILayer
    {
        [SerializeField, Required] private RectTransform _buttonClose;

        protected override void OnPreEnter(object param)
        {
            base.OnPreEnter(param);
            var assetData = UserDataManager.Instance.GetAssetData();
            var nextReceiveTime = assetData.GetAssetExtra(AssetType.Attendance);
            var canReceive = nextReceiveTime < TimeSystem.Instance.CurrentTimeUtc10.ToIntTimestamp();
            if (canReceive)
            {
                _buttonClose.gameObject.SetActive(false);
            }
        }

        public void OnClickClose()
        {
            // 보상을 받을 수 있는 상태면 닫지 않음
            var assetData = UserDataManager.Instance.GetAssetData();
            var nextReceiveTime = assetData.GetAssetExtra(AssetType.Attendance);
            var canReceive = nextReceiveTime < TimeSystem.Instance.CurrentTimeUtc10.ToIntTimestamp();
            if (canReceive)
                return;
            
            CloseThisUILayer();
        }

        public void ShowCloseButton()
        {
            _buttonClose.gameObject.SetActive(true);
            _buttonClose.DOScale(1f, 0.25f)
                .SetEase(Ease.OutBack)
                .From(0.1f);
        }

        protected override void OnBackButton(ref bool offPrevUI)
        {
            if (_buttonClose.gameObject.activeSelf)
            {
                OnClickClose();
            }
        }
    }
}