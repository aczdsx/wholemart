using RabbitDog.UIManagements;

namespace WholeMart.UI
{
    public class LobbyPage_Shop : LobbyPageBase
    {
        public override void OnEnter()
        {
            base.OnEnter();
            lobbyMain.TopPanelBar.AttachTo(CachedTr);
        }
    }
}
