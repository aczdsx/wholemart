using RabbitDog;
using RabbitDog.UIManagements;
using TMPro;
using UnityEngine;
using WholeMart;

public class PreBoosterNode : CachedMonoBehaviour
{
    [SerializeField] private AssetType assetType;
    [SerializeField] private SimpleSwapper iconSwapper;
    [SerializeField] private GameObject countNode;
    [SerializeField] private TMP_Text count;
    [SerializeField] private GameObject infiniteNode;
    [SerializeField] private TMP_Text infiniteTimer;
    [SerializeField] private GameObject selectedNode;

    private bool isInfinite;
    public bool IsInfinite => isInfinite;
    public bool isSelected = false;
    public AssetType AssetType => assetType;

    private void Awake()
    {
        // UserDataManager.OnItemChanged += OnItemChanged;
    }

    protected override void OnDestroy()
    {
        // UserDataManager.UserWallet.OnItemChanged -= OnItemChanged;
    }

    private void OnItemChanged(AssetType assetType)
    {
        if (assetType == this.assetType)
        {
            UpdateUI();
        }
    }

    public void UpdateUI()
    {
        if (assetType is AssetType.PreBooster1 or AssetType.PreBooster2)
        {
            TimerType timerType = assetType == AssetType.PreBooster1 ? TimerType.InfiniteReadyRocketTimer : TimerType.InfiniteReadySandglassTimer;
            isInfinite = TimerManager.Instance.IsRunning(timerType);
            infiniteNode.SetActive(isInfinite);
            if (isInfinite)
            {
                isSelected = true;
                selectedNode.SetActive(false);
                countNode.SetActive(false);
                return;
            }
        }
        else
        {
            infiniteNode.SetActive(false);
        }

        iconSwapper.Swap(assetType - AssetType.PreBooster1 + SimpleSwapType.Custom_0);

        if (isSelected)
        {
            countNode.SetActive(false);
            selectedNode.SetActive(true);
        }
        else
        {
            int itemCount = UserDataManager.Instance.GetAssetData().GetAssetAmount(assetType);
            countNode.SetActive(true);
            count.text = itemCount.ToString();
            selectedNode.SetActive(false);
        }
    }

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
    }

    // READY BOOSTER 용
    public void OnClick()
    {
        if (!isSelected)
        {
            if (UserDataManager.Instance.GetAssetData().GetAssetAmount(assetType) > 0)
            {
                isSelected = true;
            }
            else
            {
                SceneUILayerManager.Instance.PushUILayerAsync<PopupBoosterBuy>(assetType);
                return;
            }
        }
        else
        {
            isSelected = false;
        }

        UpdateUI();
    }
}
