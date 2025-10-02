using System;
using System.Threading;
using RabbitDog.UIManagements;
using UnityEngine;
using WholeMart;
using WholeMart.Common;
using WholeMart.UI;

public class EnterFlow_PackUnlock : LobbyEnterFlowBase
{
    private LobbyMain lobbyMain;
    private CancellationTokenSource cts;
    public EnterFlow_PackUnlock(LobbyMain lobbyMain)
    {
        this.lobbyMain = lobbyMain;
    }

    public override void Prepare()
    {
        if (IsRunnable())
            lobbyMain.AddTouchBlockRef();
    }

    public override bool IsRunnable()
    {
        if (lobbyMain.LobbyEnterInfo?.enterState != LobbyEnterInfo.EnterState.Win)
            return false;

        var clearedStage = UserDataManager.Instance.GetStageData().ClearedStage;
        var spec = SpecDataManager.Instance.GetPackByStage(clearedStage);
        if (spec == null)
            return false;

        if (spec.stage_end != clearedStage)
            return false;

        return true;
    }

    public override async Awaitable Run(Action runNextCallback, Action runKilledCallback)
    {
        cts = new CancellationTokenSource();
        var clearedStage = UserDataManager.Instance.GetStageData().ClearedStage;
        var spec = SpecDataManager.Instance.GetPackByStage(clearedStage);
        var popup = await SceneUILayerManager.Instance.PushUILayerAsync<PopupPackUnlock>(spec);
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
