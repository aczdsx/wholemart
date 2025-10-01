using System;
using RabbitDog.UIExtensions;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Pool;
using WholeMart;
using WholeMart.Common;

public class PopupMileStone : UILayer
{
    public static bool IsShowGuide
    {
        get => PlayerPrefs.GetInt("MileStoneGuide", 0) == 1;
        set
        {
            PlayerPrefs.SetInt("MileStoneGuide", value ? 1 : 0);
        }
    }

    [SerializeField] private TableView tableView;
    [SerializeField] private SlotMileStone prefabSlotMileStone;
    [SerializeField] private TMP_Text txtTime;
    [SerializeField] private BMSlider sliderGauge;
    [SerializeField] private CellItemViewCommon cellItemReward;
    [SerializeField] private SimpleSwapper[] ticketSwappers;
    
    private ObjectPool<GameObject> tableViewPool;
    private int currentSeasonId = 0;

    private GameObject OnGetTableViewCellItem(int idx)
    {
        var go = tableViewPool.Get();
        var slot = go.GetComponent<SlotMileStone>();
        slot.SetData(idx + 1);
        return slot.CachedGo;
    }

    private void OnReleaseTableViewCellItem(int idx, GameObject obj)
    {
        tableViewPool.Release(obj);
    }

    private Vector2 OnGetTableViewCellItemSize(int idx)
    {
        return prefabSlotMileStone.CachedRectTr.rect.size;
    }

    private int OnGetTotalTableViewCellItemCount()
    {
        var mileStoneData = UserDataManager.Instance.GetMileStoneData();
        return mileStoneData.MaxLevel;
    }

    protected override void Awake()
    {
        base.Awake();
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

    protected override void OnDestroy()
    {
        base.OnDestroy();
        tableView.OnGetTotalCellItemCount -= OnGetTotalTableViewCellItemCount;
        tableView.OnGetCellItemSize -= OnGetTableViewCellItemSize;
        tableView.OnReleaseCellItem -= OnReleaseTableViewCellItem;
        tableView.OnGetCellItem -= OnGetTableViewCellItem;
        tableViewPool.Dispose();
    }


    protected override void OnPreEnter(object param)
    {
        base.OnPreEnter(param);
        UpdateView();
        WaitGuide().Forget();
    }

    public void OnClickInfo()
    {
        SceneUILayerManager.Instance.PushUILayerAsync<PopupMileStoneGuide>().Forget();
    }

    private async Awaitable WaitGuide()
    {
        if (!IsShowGuide)
        {
            IsShowGuide = true;

            await Awaitable.NextFrameAsync();
            SceneUILayerManager.Instance.PushUILayerAsync<PopupMileStoneGuide>().Forget();
        }
    }

    private void UpdateView()
    {
        var mileStoneData = UserDataManager.Instance.GetMileStoneData();
        currentSeasonId = mileStoneData.Season;
        bool isMaxLevel = mileStoneData.CurrentLevel >= mileStoneData.MaxLevel;
        cellItemReward.gameObject.SetActive(!isMaxLevel);

        if (isMaxLevel)
        {
            sliderGauge.SetValue(1, 1, "Finished");
        }
        else
        {
            sliderGauge.SetValue(mileStoneData.TrimmedPoint, mileStoneData.NeedPoint);
            SpecRewardGroup reward = null;
            for (var i = 0; i < mileStoneData.MileStones.Count; i++)
            {
                if (!mileStoneData.MileStones[i]._isRewarded)
                {
                    reward = mileStoneData.MileStones[i].Spec.RewardGroups[0];
                    break;
                }
            }
            cellItemReward.SetData(new RewardData(reward, reward.RewardAmount), null);
        }

        ticketSwappers.Swap(SimpleSwapType.Custom_0 + (mileStoneData.Season - 1));

        tableView.RefreshAll();
        UpdateTimer();
    }

    private void UpdateTimer()
    {
        var mileStoneData = UserDataManager.Instance.GetMileStoneData();
        if (currentSeasonId != mileStoneData.Season)
        {
            SceneUILayerManager.Instance.PopUILayer(this);
        }
        
        txtTime.text = (mileStoneData.EndTimestamp - ServerTime.GetServerTime().ToIntTimestamp()).ToLeftTimeStringCommon();
    }

    float elapsedTime = 0f;
    private void Update()
    {
        elapsedTime += Time.deltaTime;
        if (elapsedTime >= 0.33333f)
        {
            UpdateTimer();
        }
    }
}
