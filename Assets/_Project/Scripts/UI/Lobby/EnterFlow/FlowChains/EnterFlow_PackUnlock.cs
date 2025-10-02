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
        return false;
    }

    public override async Awaitable Run(Action runNextCallback, Action runKilledCallback)
    {
        cts = new CancellationTokenSource();
        var popup = await SceneUILayerManager.Instance.PushUILayerAsync<PopupPackUnlock>();
        await popup.WaitForExit();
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
