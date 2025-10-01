using Cysharp.Text;
using RabbitDog;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using TMPro;
using UnityEngine;
using WholeMart;
using WholeMart.Common;

public class PreBoosterNode : CachedMonoBehaviour
{
    [SerializeField] private AssetType assetType;
    // [SerializeField] private SimpleSwapper iconSwapper;
    [SerializeField] private SimpleSwapper[] stateSwappers; // disable : locked, 0: 0개, 1: 1개이상, 2: 선택됬을 때, 3: 무한, 4: 공짜
    [SerializeField] private TMP_Text count;
    [SerializeField] private TMP_Text infiniteTimer;
    [SerializeField] private TMP_Text unlockLevel;

    private bool isInfinite;
    public bool IsInfinite => isInfinite;
    private bool isFree;
    public bool IsFree => isFree;
    public bool IsSelected { get; private set; }
    public AssetType AssetType => assetType;

    private void Awake()
    {
        UserAssetDataContainer.OnAssetDataChanged += OnItemChanged;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        UserAssetDataContainer.OnAssetDataChanged -= OnItemChanged;
    }

    private void OnItemChanged(AssetType assetType)
    {
        if (this.assetType == assetType)
        {
            UpdateUI();
        }
    }

    public void UpdateUI()
    {
        var nextStage = UserDataManager.Instance.GetStageData().NextStage;
        var minStage = assetType == AssetType.PreBooster1 ? SpecOptionDict.LockPreBoosterRocket : SpecOptionDict.LockPreBoosterTimer;
        if (nextStage < minStage)
        {
            stateSwappers.Swap(SimpleSwapType.Disabled);
            IsSelected = false;
            isInfinite = false;
            unlockLevel.SetTextFormat("Lv. {0}", minStage);
            return;
        }
        
        if (minStage == nextStage)
        {
            isFree = true;
            if (IsSelected)
            {
                stateSwappers.Swap(SimpleSwapType.Custom_2);
            }
            else
            {
                stateSwappers.Swap(SimpleSwapType.Custom_4);
            }
            return;
        }
        TimerType timerType = assetType == AssetType.PreBooster1 ? TimerType.InfiniteReadyRocketTimer : TimerType.InfiniteReadySandglassTimer;
        isInfinite = TimerManager.Instance.IsRunning(timerType);
        if (isInfinite)
        {
            IsSelected = true;
            stateSwappers.Swap(SimpleSwapType.Custom_3);
            return;
        }
        
        if (IsSelected)
        {
            stateSwappers.Swap(SimpleSwapType.Custom_2);
        }
        else
        {
            int itemCount = UserDataManager.Instance.GetAssetData().GetAssetAmount(assetType);
            stateSwappers.Swap(itemCount > 0 ? SimpleSwapType.Custom_1 : SimpleSwapType.Custom_0);
            count.text = itemCount.ToString();
        }
    }

    private float elapsedTime = 0f;
    public void Update()
    {
        if (!isInfinite)
        {
            return;
        }

        isInfinite = TimerManager.Instance.IsRunning(assetType == AssetType.PreBooster1 ? TimerType.InfiniteReadyRocketTimer : TimerType.InfiniteReadySandglassTimer);
        if (!isInfinite)
        {
            UpdateUI();
        }
        else
        {
            elapsedTime += Time.deltaTime;
            if (elapsedTime >= 0.33333f)
            {
                var endTime = TimerManager.Instance.GetEndTime(assetType == AssetType.PreBooster1 ? TimerType.InfiniteReadyRocketTimer : TimerType.InfiniteReadySandglassTimer);
                infiniteTimer.text = (endTime - ServerTime.GetServerTime()).ToLeftTimeStringCommon();
                elapsedTime = 0f;
            }
        }
    }

    public void OnClick()
    {
        if (!IsSelected)
        {
            if (UserDataManager.Instance.GetAssetData().GetAssetAmount(assetType) > 0)
            {
                IsSelected = true;
            }
            else
            {
                SceneUILayerManager.Instance.PushUILayerAsync<PopupBoosterBuy>(assetType).Forget();
                return;
            }
        }
        else
        {
            IsSelected = false;
        }

        UpdateUI();
    }
}
