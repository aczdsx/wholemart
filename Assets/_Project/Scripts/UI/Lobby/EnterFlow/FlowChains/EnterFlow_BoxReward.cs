using System;
using System.Threading;
using RabbitDog.UIManagements;
using UnityEngine;
using WholeMart;
using WholeMart.UI;

public class EnterFlow_BoxReward : LobbyEnterFlowBase
{
    private LobbyMain lobbyMain;
    private AssetType assetType;
    private CancellationTokenSource cts;
    public EnterFlow_BoxReward(LobbyMain lobbyMain, AssetType assetType)
    {
        this.lobbyMain = lobbyMain;
        this.assetType = assetType;
    }

    public override void Prepare()
    {
        if (IsRunnable())
            lobbyMain.AddTouchBlockRef();
    }

    public override bool IsRunnable()
    {
        var assetData = UserDataManager.Instance.GetAssetData();
        var step = assetData.GetAssetExtraHigh(assetType);
        var spec = SpecDataManager.Instance.GetSpecBoxByBoxStep(assetType, step);
        return spec.need_asset_value <= assetData.GetAssetAmount(assetType);
    }

    public override async Awaitable Run(Action runNextCallback, Action runKilledCallback)
    {
        cts = new CancellationTokenSource();
        PopupBoxReward popup = null;
        if (assetType == AssetType.LevelBoxPoint)
        {
            popup = await SceneUILayerManager.Instance.PushUILayerAsync<PopupLevelBoxReward>();
        }
        else
        {
            popup = await SceneUILayerManager.Instance.PushUILayerAsync<PopupStarBoxReward>();
        }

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
