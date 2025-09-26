using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using TMPro;
using CookApps.Iap;
using RabbitDog.UIManagements;
using WholeMart;
using WholeMart.Common;

[RegisterUILayer(UILayerType.Popup, UILayerAddressConstants.PopupPurchaseResult)]
public class PopupPurchaseResult : UILayer
{
    [SerializeField] private GameObject goSuccess;
    [SerializeField] private GameObject goFail;
    [SerializeField] private TMP_Text txtSuccessDesc;
    [SerializeField] private TMP_Text txtFailDesc;

    private EnumResult _result = EnumResult.SUCCESS;

    protected override void OnPreEnter(object param)
    {
        base.OnPreEnter(param);
        var _result = (EnumResult)param;
        InitData();
    }

    private void InitData()
    {
        switch (_result)
        {
            case EnumResult.SUCCESS:

                goSuccess.SetActive(true);
                goFail.SetActive(false);
                txtSuccessDesc.text = "PopupPurchaseSuccess_Desc".Localize();
                SoundManager.PlaySFX("sfx_rewards");

                break;
            case EnumResult.FAIL:

                goSuccess.SetActive(false);
                goFail.SetActive(true);
                txtFailDesc.text = "PopupPurchaseFail_Desc".Localize();

                break;
        }
    }
}
