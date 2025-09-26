using System.Collections;
using RabbitDog.UIManagements;
using UnityEngine;
using UnityEngine.Events;
using TMPro;
using WholeMart.Common;

[RegisterUILayer(UILayerType.Modal, "Prefabs/UI/Popup/Common/PopupCommon.prefab")]
public class PopupCommon : UILayer
{
    private class PopupCommonParam
    {
        public string title;
        public string desc;
        public (bool, string, UnityAction) btnY;
        public (bool, string, UnityAction) btnN;
        public UnityAction escapeAction;
    }
    public static async Awaitable<PopupCommon> Show(
        string title, string desc,
        (bool, string, UnityAction) btnY,
        (bool, string, UnityAction) btnN,
        UnityAction escapeAction = null)
    {
        var param = new PopupCommonParam()
        {
            title = title,
            desc = desc,
            btnN = btnN,
            btnY = btnY,
            escapeAction = escapeAction
        };
        
        var popup = await SceneUILayerManager.Instance.PushUILayerAsync<PopupCommon>(param);
        return popup;
    }
    
    [SerializeField] private TMP_Text txtTitle;
    [SerializeField] private TMP_Text txtDesc;
    [SerializeField] private BMButton buttonY;
    [SerializeField] private TMP_Text txtButtonY;
    [SerializeField] private BMButton buttonN;
    [SerializeField] private TMP_Text txtButtonN;

    private UnityAction _escapeAction = null;
    private int _timeSec = 0;

    protected override void OnPreEnter(object param)
    {
        base.OnPreEnter(param);
        StopAllCoroutines();
        buttonN.onClick.RemoveAllListeners();
        buttonY.onClick.RemoveAllListeners();
        var popupParam = param as PopupCommonParam;
        
        txtTitle.text = popupParam.title;
        txtDesc.text = popupParam.desc;

        buttonN.gameObject.SetActive(popupParam.btnN.Item1);
        if (popupParam.btnN.Item1)
        {
            txtButtonN.text = popupParam.btnN.Item2;
            buttonN.onClick.AddListener(popupParam.btnN.Item3);
        }

        buttonY.gameObject.SetActive(popupParam.btnY.Item1);
        if (popupParam.btnY.Item1)
        {
            txtButtonY.text = popupParam.btnY.Item2;
            buttonY.onClick.AddListener(popupParam.btnY.Item3);
        }

        _escapeAction = popupParam.escapeAction;
    }

    protected override void OnPostExit()
    {
        base.OnPostExit();
        StopAllCoroutines();
    }

    protected override void OnBackButton(ref bool offPrevUI)
    {
        if (_escapeAction != null)
        {
            _escapeAction?.Invoke();
        }
    }
}
