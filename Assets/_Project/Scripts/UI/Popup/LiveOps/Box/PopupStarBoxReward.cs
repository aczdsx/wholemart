using RabbitDog.UIManagements;

namespace WholeMart.UI
{
    [RegisterUILayer(UILayerType.Popup, UILayerAddressConstants.PopupStarBoxReward)]
    public class PopupStarBoxReward : PopupBoxReward
    {
        protected override AssetType AssetType => AssetType.StarBoxPoint;
    }
}