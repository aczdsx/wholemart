
using RabbitDog.UIManagements;
using TMPro;
using UnityEngine;
using WholeMart;
using WholeMart.Common;

[RegisterUILayer(UILayerType.Popup, UILayerAddressConstants.PopupHeartBuy)]
public class PopupHeartBuy : UILayer
{
    [SerializeField] private TMP_Text txtAmount;
    [SerializeField] private BMButton btnBuy;
    [SerializeField] private BMButton btnHeartRecieve;
    [SerializeField] private GameObject goHeartNormal;
    [SerializeField] private GameObject goHeartBoost;
    [SerializeField] private GameObject goHeartDefaultTimer;
    [SerializeField] private GameObject goHeartDefaultTimerIcon;
    [SerializeField] private GameObject goHeartInfinityTimer;
    [SerializeField] private TMP_Text txtDefaultInfo;
    [SerializeField] private TMP_Text txtDefaultTime;
    [SerializeField] private TMP_Text txtInfinityTime;
    [SerializeField] private RectTransform rtHeartRoot;
    [SerializeField] private GameObject goHeartRecieveRedDot;
    [SerializeField] private TMP_Text txtHeartRecieveCount;
    [SerializeField] private GameObject goGuildJoin;
    [SerializeField] private TMP_Text txtAdRemainCount;
    [SerializeField] private GameObject goAdReward;

    private string _shopId;
    
    protected override void OnPreEnter(object param)
    {
        base.OnPreEnter(param);
        goGuildJoin.SetActive(false);
        UpdateView();
    }

    public async void OnClickBuy()
    {
        // bool isHeartMax = ItemSystem.GetAmount(eItem.HEART) >= TimeContentManager.Inst.GetHeartMaxAmount();
        // bool isInfinityHeart = TimeContentManager.Inst.HasTimeBoost(eTimeBoostType.INF_HEART);
        //
        // if (isHeartMax || isInfinityHeart)
        // {
        //     PopupManager.Inst.ShowToast("Toast_Heart_Max".Localize());
        //     return;
        // }
        //
        // var consume = ShopManager.Inst.GetPrice(_shopId)[0];
        // var canBuy = ItemSystem.GetAmount(consume.spec.Type) >= consume.amount;
        //
        // if (canBuy)
        // {
        //     await ShopManager.Inst.PurchaseAsync(_shopId);
        //     Hide();
        // }
        // else if (Facade.IsGameStart)
        // {
        //     //상점 팝업 띄우기
        //     PopupManager.Show(ePopupType.SHOP);
        // }
        // else
        // {
        //     //상점탭 띄우기
        //     LobbyUI.Inst.Bottom.Select(UILobbyBottom.eViewType.SHOP);
        //
        //     //팝업 끄기
        //     Hide();
        // }
    }

    public void OnClickAdReward()
    {
        // bool isHeartMax = ItemSystem.GetAmount(eItem.HEART) >= TimeContentManager.Inst.GetHeartMaxAmount();
        // bool isInfinityHeart = TimeContentManager.Inst.HasTimeBoost(eTimeBoostType.INF_HEART);
        //
        // if (isHeartMax || isInfinityHeart)
        // {
        //     PopupManager.Inst.ShowToast("Toast_Heart_Max".Localize());
        //     return;
        // }
        //
        // AdNetworkManager.Inst.ShowRewardAd("AD_HEART", success =>
        // {
        //     if (!success)
        //         return;
        //
        //     LogManager.AD_REWARD("RewardedAd", "AD_HEART", "Heart", "1");
        //     ShopManager.Inst.PurchaseAsync("HEART_FREE_1");
        //     //광고 시청 기록
        //     PeriodicHelper.AddCount(ePeriodicId.AdHeart);
        //     PDManager.SaveImmediately();
        //
        //     //뷰 갱신
        //     UpdateView();
        //
        //     //로그
        //     // LogManager.AD_REWARD("AD_HEART", "LOBBY", "HEART", "1");
        // });
    }

    private void UpdateView()
    {
        // var curAmount = ItemSystem.GetAmount(eItem.HEART);
        // var maxAmount = TimeContentManager.Inst.GetHeartMaxAmount();
        // var diff = Math.Clamp(maxAmount - curAmount, 1, 10);
        // _shopId = $"LOBBY_HEART_BUY_{diff}";
        //
        // bool isHeartMax = curAmount >= maxAmount;
        // var reward = ShopManager.Inst.GetReward(_shopId)[0];
        // var consume = ShopManager.Inst.GetPrice(_shopId)[0];
        //
        // txtAmount.SetText(curAmount.ToString());
        //
        // btnBuy.SetValueText(consume.amount.ToString());
        // btnBuy.SetState(true);
        // //btnBuy.SetState(!isHeartMax && ItemSystem.GetAmount(consume.spec.Type) >= consume.amount);
        // //btnBuy.SetState(!isHeartMax); //재화가 부족해도 Enable
        //
        // btnHeartRecieve.gameObject.SetActive(GuildManager.Inst.IsUnlockGuildFeature.CurrentValue);
        // if (GuildManager.Inst.IsUnlockGuildFeature.CurrentValue)
        // {
        //     goHeartRecieveRedDot.SetActiveGo(GuildManager.Inst.CurrentGuild.CurrentValue != null);
        //     txtHeartRecieveCount.text = PDManager.Data.Team.EnergyReceiveRecords.Count.ToString();
        //     btnHeartRecieve.SetState(true);
        // }
        //
        // CheckHeartTime();
        //
        // rtHeartRoot.ForceLayoutRebuildChild();
        //
        // //광고보상
        // int adRemainCount = PeriodicHelper.GetRemainCount(ePeriodicId.AdHeart);
        // int dailyCount = PeriodicHelper.GetDailyCount(ePeriodicId.AdHeart);
        // bool canGetAdHeart = adRemainCount > 0 && !isHeartMax;
        // txtAdRemainCount.SetTextFormat("{0}/{1}", adRemainCount, dailyCount);
        // goAdReward.SetActive(canGetAdHeart);
    }

    private void CheckHeartTime()
    {
        // Utils.CheckHeartTime(out bool hasTimeBoost, out string heartTimeInfo);
        //
        // bool isMaxHeart = ItemSystem.GetAmount(eItem.HEART) >= TimeContentManager.Inst.GetHeartMaxAmount();
        //
        // goHeartNormal.SetActive(!hasTimeBoost);
        // goHeartBoost.SetActive(hasTimeBoost);
        // goHeartDefaultTimer.SetActive(!hasTimeBoost);
        // goHeartInfinityTimer.SetActive(hasTimeBoost);
        // txtDefaultTime.SetText(heartTimeInfo);
        // txtInfinityTime.SetText(heartTimeInfo);
        // goHeartDefaultTimerIcon.SetActive(!isMaxHeart);
        //
        // if (isMaxHeart)
        // {
        //     txtDefaultInfo.text = heartTimeInfo;
        // }
        // else
        // {
        //     txtDefaultInfo.text = "PopupLobbyHeartBuy_Time".Localize();
        // }
    }
}
