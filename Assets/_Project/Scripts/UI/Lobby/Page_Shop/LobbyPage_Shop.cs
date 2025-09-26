using RabbitDog.UIManagements;
using UnityEngine;

namespace WholeMart.UI
{
    public class LobbyPage_Shop : LobbyPageBase
    {
        [SerializeField] private ShopView shopView;
        
        public override void OnEnter()
        {
            base.OnEnter();
            lobbyMain.TopPanelBar.AttachTo(CachedTr);
            TopPanelSingleUseHelper.Instance.GetPanel(TopPanelType.Heart).gameObject.SetActive(false);
            shopView.Init(true, false);
            //Appsflyer 앱이벤트
            AppsflyerManager.Instance.SendStoreOpenEvent();
        }
    }
}
