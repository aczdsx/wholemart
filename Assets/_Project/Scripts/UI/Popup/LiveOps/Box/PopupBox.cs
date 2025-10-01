using System.Linq;
using RabbitDog.UIManagements;
using UnityEngine;
using WholeMart.Common;

namespace WholeMart.UI
{
    public abstract class PopupBox : UILayer
    {
        [SerializeField] private BMSlider slider;
        protected abstract AssetType AssetType { get; }

        protected override void OnPreEnter(object param)
        {
            base.OnPreEnter(param);
            var assetData = UserDataManager.Instance.GetAssetData();
            var step = assetData.GetAssetExtraHigh(AssetType);
            var needPoint = SpecDataManager.Instance.GetSpecBoxByBoxStep(AssetType, step).need_asset_value;
            var count = assetData.GetAssetAmount(AssetType);
            slider.SetValue(count, needPoint);
        }

        protected override void OnBackButton(ref bool offPrevUI) { }
    }
}
