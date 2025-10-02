using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using TMPro;
using UnityEngine;
using WholeMart;
using WholeMart.Common;
using WholeMart.UI;

[RegisterUILayer(UILayerType.Popup, UILayerAddressConstants.PopupMileStoneIntro)]
public class PopupMileStoneIntro : UILayer
{
    [SerializeField] private TMP_Text txtTime;

    private bool _isGuide;
    private int currentSeasonId = 0;

    protected override void OnPreEnter(object param)
    {
        base.OnPreEnter(param);
        currentSeasonId = UserDataManager.Instance.GetMileStoneData().Season;
        // ticketSwapper.Swap(SimpleSwapType.Custom_0 + (currentSeasonId - 1));
        UpdateTimer();
    }
    
    public void OnClickClose()
    {
        CloseThisUILayer();
        SceneUILayerManager.Instance.PushUILayerAsync<PopupMileStone>().Forget();
    }

    public void OnClickPlay()
    {
        CloseThisUILayer();
        SceneUILayerManager.Instance.PushUILayerAsync<PopupLobbyStart>().Forget();
    }

    protected override void OnBackButton(ref bool offPrevUI) { }

    private void UpdateTimer()
    {
        var mileStoneData = UserDataManager.Instance.GetMileStoneData();
        if (currentSeasonId != mileStoneData.Season)
        {
            CloseThisUILayer();
        }
        
        txtTime.text = (mileStoneData.EndTimestamp - ServerTime.GetServerTime().ToIntTimestamp()).ToLeftTimeStringCommon();
    }

    float elapsedTime = 0f;
    private void Update()
    {
        elapsedTime += Time.deltaTime;
        if (elapsedTime >= 0.33333f)
        {
            UpdateTimer();
        }
    }
}
