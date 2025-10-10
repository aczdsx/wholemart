using System.Collections.Generic;
using Cysharp.Text;
using UnityEngine;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using TMPro;
using WholeMart;
using WholeMart.UI;
using Random = UnityEngine.Random;

[RegisterUILayer(UILayerType.Overlay, UILayerAddressConstants.PopupItemRewardEffect)]
public class PopupItemRewardEffect : UILayer
{
    public class PopupItemRewardEffectParam
    {
        public List<(RewardData reward, bool hasSrcPos, Vector3 srcPos)> dataList = new ();
        
        public void AddReward(RewardData reward, Vector3 srcPosition)
        {
            dataList.Add((reward, true, srcPosition));
        }
        
        public void AddReward(RewardData reward)
        {
            dataList.Add((reward, false, default));
        }
    }
    
    [SerializeField] private UIBezierLauncher bezierLauncher;
    [SerializeField] private UIBezierLauncher coinLauncher;
    [SerializeField] private UIBezierMover coinMoverOrigin;
    [SerializeField] private TMP_Text coinText;
    [SerializeField] private RectTransform srcPositionRoot;
    [SerializeField] private float radius;
    [SerializeField] private float radiusHole;
    [SerializeField] private CellItemViewCommon itemViewOrigin;

    private List<CellItemViewCommon> itemViews = new ();
    private bool isRunning = false;
    public PopupItemRewardEffectParam effectData;
    private bool isCoinChecked = false;

    protected override void Awake()
    {
        base.Awake();
        coinLauncher.OnLaunched += OnLaunched;
        coinLauncher.OnArrived += OnCoinArrived;
        coinLauncher.OnArrived += OnArrived;
        coinLauncher.OnDestroyed += OnCoinLauncherDestroyed;
        bezierLauncher.OnLaunched += OnLaunched;
        bezierLauncher.OnArrived += OnArrived;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        coinLauncher.OnLaunched -= OnLaunched;
        coinLauncher.OnArrived -= OnCoinArrived;
        coinLauncher.OnArrived -= OnArrived;
        coinLauncher.OnDestroyed -= OnCoinLauncherDestroyed;
        bezierLauncher.OnLaunched -= OnLaunched;
        bezierLauncher.OnArrived -= OnArrived;
    }

    protected override void OnPreEnter(object param)
    {
        base.OnPreEnter(param);
        var originPos = srcPositionRoot.position;
        effectData = param as PopupItemRewardEffectParam;

        var lobbyMain = SceneUILayerManager.Instance.GetUILayer<LobbyMain>();
        bool hasPlayButton = false;
        RectTransform playButton = null;
        if (lobbyMain != null)
        {
            playButton = lobbyMain.GetPage<LobbyPage_Home>().PlayButton;
            hasPlayButton = playButton.gameObject.activeInHierarchy;
        }

        var coinPanel = TopPanelSingleUseHelper.Instance.GetPanel(TopPanelType.Coin);
        var heartPanel = TopPanelSingleUseHelper.Instance.GetPanel(TopPanelType.Heart);
        var hasCoinPanel = coinPanel.CachedGo.activeInHierarchy;
        var hasHeartPanel = heartPanel.CachedGo.activeInHierarchy;
        
        for (var i = 0; i < effectData.dataList.Count; i++)
        {
            var data = effectData.dataList[i];
            var reward = data.reward;
            if (reward.Reward.RewardType != RewardType.Asset)
                continue;
            var assetType = (AssetType)reward.Reward.RewardId;
            if (assetType == AssetType.Coin && hasCoinPanel)
            {
                var moverCount = Mathf.Clamp(Mathf.Log(reward.Amount, 2), 1, 15);
                for (var j = 0; j < moverCount; j++)
                {
                    var moverGo = Instantiate(coinMoverOrigin.CachedGo, CachedRectTr);
                    moverGo.SetActive(true);
                    var coinMover = moverGo.GetComponent<UIBezierMover>();
                    if (!data.hasSrcPos)
                    {
                        data.srcPos = coinMoverOrigin.CachedTr.position;
                    }
                    coinMover.startPoint = data.srcPos;
                    coinMover.endPoint = coinPanel.Icon.position;
                    coinLauncher.AddMover(coinMover);
                }
                coinText.SetTextFormat("+{0}", reward.Amount);
                coinText.transform.position = data.srcPos;
                coinText.transform.SetAsLastSibling();
                coinText.gameObject.SetActive(true);
                coinLauncher.Initialize(coinPanel.Icon);
                coinLauncher.LaunchAsync().Forget();
                continue;
            }

            var itemViewGo = Instantiate(itemViewOrigin.gameObject, CachedRectTr);
            var itemView = itemViewGo.GetComponent<CellItemViewCommon>();
            itemViewGo.SetActive(true);
            itemView.SetData(reward, null);
            itemViews.Add(itemView);
            var mover = itemView.GetComponent<UIBezierMover>();
            if (data.hasSrcPos)
            {
                mover.startPoint = data.srcPos;
            }
            else
            {
                srcPositionRoot.position = originPos;
                var vector = Random.insideUnitCircle * radius;
                srcPositionRoot.anchoredPosition += vector;
                srcPositionRoot.anchoredPosition += vector.normalized * radiusHole;
                mover.startPoint = srcPositionRoot.position;
            }

            mover.CachedTr.position = mover.startPoint;
            
            if (assetType is AssetType.Heart or AssetType.InfiniteHeart)
            {
                mover.endPoint = hasHeartPanel ? heartPanel.Icon.transform.position : mover.startPoint;
            }
            else if (assetType is AssetType.Coin)
            {
                mover.endPoint = mover.startPoint;
            }
            else
            {
                mover.endPoint = hasPlayButton ? playButton.position : mover.startPoint;
            }
            
            bezierLauncher.AddMover(mover);
        }

        bezierLauncher.Initialize();
        bezierLauncher.LaunchAsync().Forget();
        isRunning = true;
    }
    
    private void OnLaunched(int index, int totalCount)
    {
        SoundManager.PlaySFX("sfx_stage_clear_gold_start");
    }
    
    private void OnArrived(int index, int totalCount)
    {
        SoundManager.PlaySFX("sfx_stage_clear_gold_end");
    }
    
    private void OnCoinArrived(int index, int totalCount)
    {
        if (isCoinChecked)
            return;
        isCoinChecked = true;
        var coinAmount = 0;
        foreach (var (reward, _, _) in effectData.dataList)
        {
            if (reward.Reward.RewardType == RewardType.Asset && (AssetType)reward.Reward.RewardId == AssetType.Coin)
            {
                coinAmount += (int)reward.Amount;
            }
        }
        UserDataManager.Instance.GetAssetData().DecreaseExtra(AssetType.Coin, coinAmount);
    }
    
    private void OnCoinLauncherDestroyed()
    {
        if (isCoinChecked)
            return;

        var coinAmount = 0;
        foreach (var (reward, _, _) in effectData.dataList)
        {
            if (reward.Reward.RewardType == RewardType.Asset && (AssetType)reward.Reward.RewardId == AssetType.Coin)
            {
                coinAmount += (int)reward.Amount;
            }
        }
        UserDataManager.Instance.GetAssetData().DecreaseExtra(AssetType.Coin, coinAmount);
    }
}
