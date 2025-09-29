using RabbitDog.UIManagements;
using UnityEngine;

namespace WholeMart.UI
{
    [RegisterUILayer(UILayerType.Popup, UILayerAddressConstants.PopupLevelFail_Time)]
    public class PopupLevelFail_Time : PopupLevelFail
    {
        protected override void OnPreEnter(object param)
        {
            base.OnPreEnter(param);
        }
    }
}
