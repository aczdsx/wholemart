using System.Collections;
using System.Collections.Generic;
using System.Linq;
using RabbitDog.UIManagements;
using TMPro;
using UnityEngine;
using WholeMart;
using WholeMart.Common;

public class LobbyLobbyMileStone : LobbyHudBase
{
    [SerializeField] private GameObject goRoot;
    [SerializeField] private TMP_Text txtTime;
    [SerializeField] private BMSlider sliderGauge;
    [SerializeField] private CellItemViewCommon cellReward;
    [SerializeField] private SimpleSwapper ticket;
    [SerializeField] private Transform trIconRoot;
    [SerializeField] private GameObject goActive;
    [SerializeField] private GameObject goLock;
    [SerializeField] private TMP_Text txtLock;
    [SerializeField] private Animator animator;

    private bool _isRewarding = false;
    private RewardBundle _rewardBundle;

    public void OnClick()
    {
        var mileStoneData = UserDataManager.Instance.GetMileStoneData();
        if (!mileStoneData.IsShowIntro)
        {
            // SceneUILayerManager.Instance.PushUILayerAsync<PopupMileStoneIntro>();
        }
        else
        {
            // SceneUILayerManager.Instance.PushUILayerAsync<PopupMileStone>();
        }
    }
}
