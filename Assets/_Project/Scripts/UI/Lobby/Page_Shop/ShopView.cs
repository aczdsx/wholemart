using System.Collections.Generic;
using System.Linq;
using RabbitDog.UIExtensions;
using UnityEngine;
using UnityEngine.Pool;
using WholeMart;

public class ShopView : MonoBehaviour
{
    [SerializeField] private TableView tableView;
    [SerializeField] private GameObject goFoldBtn;
    
    private List<SpecShop> _specs = new();
    private Dictionary<int, ShopProductNode> _dicCells = new();

    private bool _isFolded = true;
    private bool _isShowSequence = false;

    private void OnEnable()
    {
        // IAPManager.Inst.OnProcessDone.AddListener(InitView);
    }

    private void OnDisable()
    {
        // IAPManager.Inst.OnProcessDone.RemoveListener(InitView);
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
            return new Vector2(400, 200);
        }
        return new Vector2(200, 400);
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
                var go = new GameObject("ShopProductNode", typeof(ShopProductNode));
                go.transform.SetParent(tableView.content);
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
        goFoldBtn.SetActive(_isFolded);
        goFoldBtn.transform.SetAsLastSibling();
        tableView.RefreshAll();
    }

    private void InitData()
    {
        _specs.Clear();

        if (_isFolded)
        {
            _specs = SpecDataManager.Instance.SpecShop.All.Where(x => x.CanPurchase() && x.sort_order % 10 < 2).OrderBy(x => x.sort_order).ToList();
        }
        else
        {
            _specs = SpecDataManager.Instance.SpecShop.All.Where(x => x.CanPurchase()).OrderBy(x => x.sort_order).ToList();
        }
    }

    private void OnBuyDone(SpecShop shopInfo)
    {
        // var rewardBundle = new RewardBundle();
        //
        // foreach (var (spec, amount) in ShopManager.Inst.GetReward(shopInfo.shop_id))
        // {
        //     rewardBundle.Add((eItem) spec.ItemId, amount);
        // }
        //
        // InitView();
        //
        // if (_isShowSequence)
        // {
        //     if (shopInfo.purchase_type is eShopPurchaseType.FREE or eShopPurchaseType.AD)
        //     {
        //         var droppedItems = DroppedItemManager.Inst.CreateFloatingLightSmall(eItem.GOLD, 20, true, trShopCenter, trGold, onComplete: () =>
        //         {
        //             //커런시 뷰 언락
        //             UICurrencyView.Unlock();
        //             FeedBackManager.HapticLobbyClick();
        //         });
        //     }
        //     else
        //     {
        //         ItemSystem.ShowLobbyDropReward(rewardBundle).Forget();
        //     }
        // }
        // else
        // {
        //     PopupManager.Show(ePopupType.SHOP_REWARD).ContinueWith(p => p.CastObj<PopupShopReward>().SetData(rewardBundle));
        //     UICurrencyView.Unlock();
        //
        //     PopupManager.Hide(ePopupType.SHOP);
        // }
    }
}
