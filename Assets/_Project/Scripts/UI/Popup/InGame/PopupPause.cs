using RabbitDog.UIManagements;
using RabbitDog.Utility;
using WholeMart;
using WholeMart.InGame;
using WholeMart.UI;

[RegisterUILayer(UILayerType.Popup, UILayerAddressConstants.PopupPause)]
public class PopupPause : UILayer
{
    private InGameContext context;
    
    protected override void OnPreEnter(object param)
    {
        base.OnPreEnter(param);
        context = param as InGameContext;
        context.IsGamePaused = true;
    }

    protected override void OnPostExit()
    {
        base.OnPostExit();
        context.IsGamePaused = false;
        context = null;
    }

    public void GoToLobby()
    {
        var stageId = context.EnterInfo.StageInfo.StageId;
        if (stageId == 1 || stageId == 2)
        {
            // 게임 시작 전에는 팝업을 띄우지 않고 바로 로비로 이동
            InGameSession.EndScene(new LobbyEnterInfo
            {
                enterState = LobbyEnterInfo.EnterState.Fail
            });
            return;
        }

        if (InGameLoseItem.GetLoseItems(context).Count > 0)
        {
            SceneUILayerManager.Instance.PushUILayerAsync<PopupPauseExit>(context);
        }
        else
        {
            InGameSession.EndScene(new LobbyEnterInfo
            {
                enterState = LobbyEnterInfo.EnterState.Fail
            });
        }
    }

    public void OnClickSetting()
    {
        SceneUILayerManager.Instance.PushUILayerAsync<PopupSetting>().Forget();
    }
}
