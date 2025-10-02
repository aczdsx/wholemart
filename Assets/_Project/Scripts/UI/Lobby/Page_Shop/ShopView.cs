using System.Collections.Generic;
using System.Linq;
using CookApps.Iap.Result;
using RabbitDog.UIExtensions;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using UnityEngine;
using UnityEngine.Pool;
using WholeMart;
using WholeMart.UI;

public class ShopView : MonoBehaviour
{
    [SerializeField] private TableView tableView;
    [SerializeField] private GameObject goFoldBtn;
    
    private List<SpecShop> _specs = new();

    private bool _isFolded = true;
    private bool _isShowSequence = false;

    private void OnEnable()
    {
        CookAppsIapWrapper.OnPurchaseSuccess += OnAfterPurchase;
    }

    private void OnDisable()
    {
        CookAppsIapWrapper.OnPurchaseSuccess -= OnAfterPurchase;
    }

    private ObjectPool<GameObject> tableViewPool;

    private GameObject OnGetTableViewCellItem(int idx)
    {
        var go = tableViewPool.Get();
        var slot = go.GetComponent<ShopProductNode>();
        slot.UpdateUI(_specs[idx]);
        return slot.CachedGo;
    }

    private void OnReleaseTableViewCellItem(int idx, GameObject obj)
    {
        tableViewPool.Release(obj);
    }

    private Vector2 OnGetTableViewCellItemSize(int idx)
    {
        if (_specs[idx].group == ShopGroupType.CoinPack)
        {
            return new Vector2(1000, 200);
        }
        return new Vector2(1000, 534);
    }

    private int OnGetTotalTableViewCellItemCount()
    {
        return _specs.Count;
    }

    private void Awake()
    {
        tableView.OnGetTotalCellItemCount += OnGetTotalTableViewCellItemCount;
        tableView.OnGetCellItemSize += OnGetTableViewCellItemSize;
        tableView.OnReleaseCellItem += OnReleaseTableViewCellItem;
        tableView.OnGetCellItem += OnGetTableViewCellItem;

        tableViewPool = new ObjectPool<GameObject>(
            () =>
            {
                var go = new GameObject("ShopProductNode", typeof(ShopProductNode), typeof(RectTransform));
                var rectTr = go.GetComponent<RectTransform>();
                rectTr.sizeDelta = new Vector2(1000, 200);
                go.transform.SetParent(tableView.content, false);
                return go;
            },
            obj => obj.SetActive(true),
            obj => obj.SetActive(false),
            Destroy,
            false
        );
    }

    protected void OnDestroy()
    {
        tableView.OnGetTotalCellItemCount -= OnGetTotalTableViewCellItemCount;
        tableView.OnGetCellItemSize -= OnGetTableViewCellItemSize;
        tableView.OnReleaseCellItem -= OnReleaseTableViewCellItem;
        tableView.OnGetCellItem -= OnGetTableViewCellItem;
        tableViewPool.Dispose();
    }

    internal void Init(bool isShowSequence, bool initialFolded)
    {
        _isFolded = initialFolded;
        _isShowSequence = isShowSequence;

        InitView();
    }

    public void OnClickFoldBtn()
    {
        _isFolded = !_isFolded;
        InitView();
    }

    private void InitView()
    {
        InitData();
        // if (goFoldBtn != null)
        // {
        //     goFoldBtn.SetActive(_isFolded);
        //     goFoldBtn.transform.SetAsLastSibling();
        // }
        tableView.RefreshAll();
    }

    private void InitData()
    {
        _specs.Clear();

        if (_isFolded)
        {
            _specs = SpecDataManager.Instance.SpecShop.All.Where(x => x.CanPurchase() && x.sort_order % 10 < 3).OrderBy(x => x.sort_order).ToList();
        }
        else
        {
            _specs = SpecDataManager.Instance.SpecShop.All.Where(x => x.CanPurchase()).OrderBy(x => x.sort_order).ToList();
        }
    }

    private void OnAfterPurchase(PurchaseResult result)
    {
        var shopInfo = SpecDataManager.Instance.GetSpecShopByProductId(result.ProductId);
        var rewardBundle = new RewardBundle();
        var rewards = shopInfo.RewardGroups;
        for (var i = 0; i < rewards.Count; i++)
        {
            rewardBundle.Add(rewards[i], rewards[i].RewardAmount);
        }

        InitView();
        
        PurchaseProcess(shopInfo).Forget();
    }
    
    public async Awaitable PurchaseProcess(SpecShop shopInfo)
    {
        // 연출
        var popup = await SceneUILayerManager.Instance.PushUILayerAsync<PopupPurchaseResult>();
        if (_isShowSequence)
        {
            if (shopInfo.group is not ShopGroupType.CoinPack)
            {
                var lobbyMain = SceneUILayerManager.Instance.GetUILayer<LobbyMain>();
                lobbyMain.GoTo(LobbyPageType.Lobby);
            }
        }
        await popup.WaitForExit();
        var data = new PopupItemRewardEffect.PopupItemRewardEffectParam();
        for (var i = 0; i < shopInfo.RewardGroups.Count; i++)
        {
            data.AddReward(new RewardData(shopInfo.RewardGroups[i], shopInfo.RewardGroups[i].RewardAmount));
        }
        await SceneUILayerManager.Instance.PushUILayerAsync<PopupItemRewardEffect>(data);
    }
}
