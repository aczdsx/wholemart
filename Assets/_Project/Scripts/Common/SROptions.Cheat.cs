using System.ComponentModel;
using UnityEngine;
using WholeMart;

#if __SRD
public partial class SROptions
{
    [Category("아이템")] public AssetType ItemType { get; set; } = AssetType.Coin;
    [Category("아이템")] public int ItemAmount { get; set; } = 1;

    [Category("아이템")]
    public void 하드커런시_지급()
    {
        UserDataManager.Instance.GetAssetData().AddAsset(ItemType, ItemAmount);
    }

    [Category("스테이지")] public int Stage { get; set; } = 1;

    [Category("스테이지")]
    public void 스테이지_이동()
    {
        UserDataManager.Instance.GetStageData().ForceSetStage(Stage);
    }

    [Category("스테이지")]
    public void 스테이지_승리()
    {
        WholeMart.InGame.InGameManager.Instance.ForceClearStage();
    }

    [Category("스테이지")]
    public void 스테이지_패배()
    {
        WholeMart.InGame.InGameManager.Instance.ForceFailStage();
    }
    
    [Category("인앱결제")]
    public void 구매_기록_삭제()
    {
        UserDataManager.Instance.GetShopData().ClearPurchaseHistory();
    }

    [Category("레벨_상자")] public int LevelBoxPointAdd { get; set; } = 0;

    [Category("레벨_상자")]
    public void 레벨_상자_갯수_증가()
    {
        UserDataManager.Instance.GetBasicData().AddLevelBoxCount(LevelBoxPointAdd);
    }

    [Category("마일스톤_이벤트")] public int MileStoneRewardAdd { get; set; } = 0;

    [Category("마일스톤_이벤트")]
    public void 마일스톤_이벤트_보상_추가_인게임에서만_동작()
    {
        var manager = WholeMart.InGame.InGameManager.Instance;
        if (manager != null)
        {
            WholeMart.InGame.InGameManager.Instance.Context.AddTicketGatheredCount(MileStoneRewardAdd);
        }
    }

    [Category("언어")]
    public SystemLanguage Language { get; set; } = SystemLanguage.English;
    [Category("언어")]
    public void 언어_변경()
    {
        LocalizationManager.Instance.ChangeLanguage(Language);
    }
}
#endif
