using System.Collections.Generic;
using System.Linq;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using TMPro;
using UnityEngine;
using WholeMart;
using WholeMart.InGame;
using WholeMart.UI;

public enum InGameLoseItemType
{
    HEART,
    MILESTONE,
    WINNING_STREAK,
}

public struct InGameLoseItem
{
    public InGameLoseItemType item;
    public int count;

    public InGameLoseItem(InGameLoseItemType _item, int _count)
    {
        item = _item;
        count = _count;
    }

    public static List<InGameLoseItem> GetLoseItems(InGameContext context)
    {
        List<InGameLoseItem> loseItems = new ();
        bool isUseHeart = !context.EnterInfo.IsInfHeart;
        if (isUseHeart && context.EnterInfo.StageInfo.StageId > 2)
            loseItems.Add(new InGameLoseItem(InGameLoseItemType.HEART, 1));
        if (context.TicketGatheredCount > 0)
            loseItems.Add(new InGameLoseItem(InGameLoseItemType.MILESTONE, context.TicketGatheredCount));
        var stageId = context.EnterInfo.StageInfo.StageId;
        if (stageId >= SpecOptionDict.LockStageWinningStreak)
        {
            var winStreak = UserDataManager.Instance.GetBasicData().WinStreak;
            var maxWinningStreak = SpecDataManager.Instance.SpecStreak.All.Max(x => x.streak_step);
            winStreak = Mathf.Clamp(winStreak, 0, maxWinningStreak);
            if (winStreak > 0)
                loseItems.Add(new InGameLoseItem(InGameLoseItemType.WINNING_STREAK, winStreak));
        }
        
        return loseItems;
    }
}

[RegisterUILayer(UILayerType.Popup, UILayerAddressConstants.PopupPauseExit)]
public class PopupPauseExit : UILayer
{

    [SerializeField] private GameObject goHeartIcon;
    [SerializeField] private GameObject goWinningStreak;
    [SerializeField] private List<GameObject> goWinningStreakBoxs;
    [SerializeField] private GameObject goMileStone;
    [SerializeField] private SimpleSwapper goMileStoneTicket;
    [SerializeField] private TMP_Text txtMileStoneTicketCount;

    private InGameContext context;
    
    protected override void OnPreEnter(object param)
    {
        base.OnPreEnter(param);
        
        context = param as InGameContext;
        var loseItems = InGameLoseItem.GetLoseItems(context);
        var iconCount = 0;
        var isLoseHeart = loseItems.Exists(x => x.item == InGameLoseItemType.HEART);
        iconCount += isLoseHeart ? 1 : 0;
        goHeartIcon.SetActive(isLoseHeart);

        var loseMileStone = loseItems.Find(x => x.item == InGameLoseItemType.MILESTONE);
        iconCount += loseMileStone.count > 0 ? 1 : 0;
        goMileStone.SetActive(loseMileStone.count > 0);
        if (loseMileStone.count > 0)
        {
            goMileStoneTicket.Swap(SimpleSwapType.Custom_0 + (context.EnterInfo.CurrentChallengeInfo.PropType - PropType.Ticket_1));
            txtMileStoneTicketCount.text = $"{loseMileStone.count}";
        }

        var loseWinStreak = loseItems.Find(x => x.item == InGameLoseItemType.WINNING_STREAK);
        if (loseWinStreak.count > 0)
        {
            iconCount++;
            goWinningStreak.SetActive(loseWinStreak.count > 0);
            for (var i = 0; i < goWinningStreakBoxs.Count; i++)
            {
                goWinningStreakBoxs[i].SetActive(i + 1 == loseWinStreak.count);
            }
        }
        else
        {
            goWinningStreak.SetActive(false);
        }
    }

    public void OnClickGoToLobby()
    {
        var stageData = UserDataManager.Instance.GetStageData();
        stageData.FailStage();
        
        InGameSession.InGameFailProcess(context, InGameFailType.UserQuit);

        InGameSession.EndScene(new LobbyEnterInfo
        {
            enterState = LobbyEnterInfo.EnterState.Fail
        }).Forget();
    }
}
