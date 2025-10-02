using System.Collections.Generic;
using UnityEngine;
using RabbitDog.UIManagements;
using TMPro;
using WholeMart;
using WholeMart.UI;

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
    [SerializeField] private CellItemViewCommon itemViewOrigin;

    private List<CellItemViewCommon> itemViews = new ();
    
    protected override void OnPreEnter(object param)
    {
        base.OnPreEnter(param);
        var originPos = srcPositionRoot.position;
        var effectData = param as PopupItemRewardEffectParam;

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
                srcPositionRoot.anchoredPosition += Random.insideUnitCircle * radius;
                mover.startPoint = srcPositionRoot.position;
            }
            
            if (assetType is AssetType.Heart or AssetType.InfiniteHeart)
            {
                mover.endPoint = hasHeartPanel ? heartPanel.CachedRectTr.position : mover.startPoint;
            }
            else if (assetType is AssetType.Coin)
            {
                mover.endPoint = mover.startPoint;
            }
            else
            {
                mover.endPoint = hasPlayButton ? playButton.position : mover.startPoint;
            }
            
            bezierLauncher.movers.Add(mover);
        }
    }
}
