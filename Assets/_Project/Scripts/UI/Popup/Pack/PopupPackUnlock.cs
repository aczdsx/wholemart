using RabbitDog.UIManagements;
using TMPro;
using UnityEngine;
using WholeMart;
using WholeMart.Common;
using WholeMart.UI;

[RegisterUILayer(UILayerType.Overlay, UILayerAddressConstants.PopupPackUnlock)]
public class PopupPackUnlock : UILayer 
{
    [SerializeField] private CellPack cellPack;
    [SerializeField] private TMP_Text txtTitle;

    private SpecPack _spec;

    protected override void OnPreEnter(object param)
    {
        base.OnPreEnter(param);
        _spec = param as SpecPack;
        UpdateView(); 
    }

    private void UpdateView()
    {
        var strName = $"PropTheme_{_spec.theme}".Localize();
        cellPack.SetData(_spec);
        txtTitle.text = "PopupPackUnlock_Title".Localize(strName);

        SoundManager.PlaySFX("sfx_popup_unlock");
    }
}
