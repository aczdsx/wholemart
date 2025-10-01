using RabbitDog.UIManagements;

namespace WholeMart.UI
{
    [RegisterUILayer(UILayerType.Popup, UILayerAddressConstants.PopupStarBox)]
    public class PopupStarBox : PopupBox
    {
        protected override AssetType AssetType => AssetType.StarBoxPoint;
    }
}