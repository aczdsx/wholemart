using System;
using System.Threading;
using RabbitDog.UIManagements;
using UnityEngine;
using WholeMart;
using WholeMart.UI;

public class EnterFlow_ItemTutorial : LobbyEnterFlowBase
{
    private LobbyMain lobbyMain;
    private CancellationTokenSource cts;
    public EnterFlow_ItemTutorial(LobbyMain lobbyMain)
    {
        this.lobbyMain = lobbyMain;
    }

    public override void Prepare()
    {
        if (IsRunnable())
            lobbyMain.AddTouchBlockRef();
    }

    private AssetType GetTutorialAssetType()
    {
        var stageData = UserDataManager.Instance.GetStageData();
        var stageId = stageData.NextStage;
        return stageId switch
        {
            3 => AssetType.InGameItem1,
            5 => AssetType.InGameItem2,
            7 => AssetType.InGameItem3,
            9 => AssetType.InGameItem4,
            _ => AssetType.None
        };
    }
    
    public int GetTutorialId()
    {
        var stageData = UserDataManager.Instance.GetStageData();
        var stageId = stageData.NextStage;
        return stageId switch
        {
            3 => 101,
            5 => 102,
            7 => 103,
            9 => 104,
            _ => -1
        };
    }
    
    public override bool IsRunnable()
    {
        var tutorialData = UserDataManager.Instance.GetTutorialData();
        var tutorialId = GetTutorialId();
        if (tutorialId == -1)
            return false;
        if (tutorialData.IsCompleted(GetTutorialId()))
            return false;
        return true;
    }

    public override async Awaitable Run(Action runNextCallback, Action runKilledCallback)
    {
        cts = new CancellationTokenSource();
        var tutorialData = UserDataManager.Instance.GetTutorialData();
        tutorialData.CompleteTutorial(GetTutorialId());
        var assetType = GetTutorialAssetType();
        var popup = await SceneUILayerManager.Instance.PushUILayerAsync<PopupItemUnlock>(assetType);
        await popup.WaitForExit();
        if (cts.IsCancellationRequested)
            return;
        lobbyMain.ReleaseTouchBlockRef();
        runNextCallback?.Invoke();
    }

    public override void ForceKill()
    {
        base.ForceKill();
        if (cts == null)
            return;
        
        cts.Cancel();
        cts.Dispose();
        cts = null;
    }
}
