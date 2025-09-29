using RabbitDog.UIManagements;
using UnityEngine;

[RegisterUILayer(UILayerType.Popup, "")]
public class PopupShop : UILayer
{
    [SerializeField] private ShopView shopView;

    protected override void OnPreEnter(object param)
    {
        base.OnPreEnter(param);
        shopView.Init(false, false);
    }
}
