using System;
using System.Threading;
using RabbitDog.UIManagements;
using UnityEngine;
using WholeMart;
using WholeMart.Common;
using WholeMart.UI;

public class EnterFlow_DailyBonus : LobbyEnterFlowBase
{
    private LobbyMain lobbyMain;
    private CancellationTokenSource cts;
    public EnterFlow_DailyBonus(LobbyMain lobbyMain)
    {
        this.lobbyMain = lobbyMain;
    }

    public override void Prepare()
    {
        if (IsRunnable())
            lobbyMain.AddTouchBlockRef();
    }

    private bool CanReceive()
    {
        var stage = UserDataManager.Instance.GetStageData().NextStage;
        if (stage < SpecOptionDict.LockDailyGift)
            return false;
        
        var assetData = UserDataManager.Instance.GetAssetData();
        var nextReceiveTime = assetData.GetAssetExtra(AssetType.Attendance);
        var canReceive = nextReceiveTime < TimeSystem.Instance.CurrentTimeUtc10.ToIntTimestamp();
        return canReceive;
    }
    
    public override bool IsRunnable()
    {
        return CanReceive();
    }

    public override async Awaitable Run(Action runNextCallback, Action runKilledCallback)
    {
        cts = new CancellationTokenSource();
        var popup = await SceneUILayerManager.Instance.PushUILayerAsync<PopupDailyGift>();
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
