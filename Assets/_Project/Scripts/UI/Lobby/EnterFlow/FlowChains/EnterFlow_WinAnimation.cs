using System;
using System.Threading;
using UnityEngine;
using WholeMart.UI;

public class EnterFlow_WinAnimation : LobbyEnterFlowBase
{
    private LobbyMain lobbyMain;
    private CancellationTokenSource cts;
    public EnterFlow_WinAnimation(LobbyMain lobbyMain)
    {
        this.lobbyMain = lobbyMain;
    }

    public override void Prepare()
    {
        var homePage = lobbyMain.GetPage<LobbyPage_Home>();
        homePage.PrepareHudWinAnimation();
    }

    public override bool IsRunnable()
    {
        return true;
    }

    public override async Awaitable Run(Action runNextCallback, Action runKilledCallback)
    {
        cts = new CancellationTokenSource();
        var homePage = lobbyMain.GetPage<LobbyPage_Home>();
        if (lobbyMain.LobbyEnterInfo?.enterState == LobbyEnterInfo.EnterState.Win)
            await homePage.PlayCartClearAnimation(cts.Token);
        await homePage.PlayHudWinAnimation(cts.Token);
        if (cts.IsCancellationRequested)
            return;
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
