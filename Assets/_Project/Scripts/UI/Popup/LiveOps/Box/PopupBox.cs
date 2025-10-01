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
            var needPoint = 0;
            if (AssetType == AssetType.LevelBoxPoint)
            {
                needPoint = SpecDataManager.Instance.SpecLevelBox.All.First(x => x.box_step == step).need_asset_value;
            }
            else if (AssetType == AssetType.StarBoxPoint)
            {
                needPoint = SpecDataManager.Instance.SpecStarBox.All.First(x => x.box_step == step).need_asset_value;
            }
            var count = assetData.GetAssetAmount(AssetType);
            slider.SetValue(count, needPoint);
        }
    }
}
