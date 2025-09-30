using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Text;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using WholeMart.Common;
using WholeMart.InGame;

namespace WholeMart.UI
{
    [RegisterUILayer(UILayerType.Popup, UILayerAddressConstants.PopupLobbyStart)]
    public class PopupLobbyStart : UILayer
    {
        [SerializeField] private LevelReadyView view;

        private bool isRetryPopup;
        
        protected override void OnPreEnter(object param)
        {
            base.OnPreEnter(param);
            isRetryPopup = param is true;
            view.UpdateView(isRetryPopup);
            TopPanelBar.AddToUILayer(this, TopPanelType.Heart);
        }
        
        public void OnClickClose()
        {
            if (isRetryPopup)
            {
                InGameSession.EndScene(new LobbyEnterInfo { enterState = LobbyEnterInfo.EnterState.Fail }).Forget();
            }
            else
            {
                SceneUILayerManager.Instance.PopUILayer(this);
            }
        }
    }
}
