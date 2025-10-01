using RabbitDog.UIManagements;

namespace WholeMart.UI
{
    [RegisterUILayer(UILayerType.Popup, UILayerAddressConstants.PopupLevelBoxReward)]
    public class PopupLevelBoxReward : PopupBoxReward
    {
        protected override AssetType AssetType => AssetType.LevelBoxPoint;
    }
}