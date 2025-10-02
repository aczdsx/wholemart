using RabbitDog.UIManagements;

namespace WholeMart.UI
{
    [RegisterUILayer(UILayerType.Overlay, UILayerAddressConstants.PopupStarBoxReward)]
    public class PopupStarBoxReward : PopupBoxReward
    {
        protected override AssetType AssetType => AssetType.StarBoxPoint;
    }
}