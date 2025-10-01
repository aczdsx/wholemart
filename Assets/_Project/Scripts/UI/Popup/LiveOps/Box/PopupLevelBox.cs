using RabbitDog.UIManagements;

namespace WholeMart.UI
{
    [RegisterUILayer(UILayerType.Popup, UILayerAddressConstants.PopupLevelBox)]
    public class PopupLevelBox : PopupBox
    {
        protected override AssetType AssetType => AssetType.LevelBoxPoint;
    }
}