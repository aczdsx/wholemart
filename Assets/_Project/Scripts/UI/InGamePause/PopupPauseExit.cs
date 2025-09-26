using System.Collections.Generic;
using System.Linq;
using RabbitDog.UIManagements;
using TMPro;
using UnityEngine;
using WholeMart;
using WholeMart.InGame;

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
        if (isUseHeart)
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

[RegisterUILayer(UILayerType.Popup, "")]
public class PopupPauseExit : UILayer
{

    [SerializeField] private GameObject goHeartIcon;
    [SerializeField] private GameObject goWinningStreak;
    [SerializeField] private List<GameObject> goWinningStreakBoxs;
    [SerializeField] private GameObject goCompetitionIcon;
    [SerializeField] private GameObject goJetpackIcon;
    [SerializeField] private GameObject goMileStone;
    [SerializeField] private GameObject[] goMileStoneTickets;
    [SerializeField] private TMP_Text txtMileStoneTicketCount;

    private InGameContext context;
    
    protected override void OnPreEnter(object param)
    {
        base.OnPreEnter(param);
        
        context = param as InGameContext;
        bool isUseHeart = !context.EnterInfo.IsInfHeart;
        var iconCount = 0;
        iconCount += isUseHeart ? 1 : 0;
        goHeartIcon.SetActive(isUseHeart);

        iconCount += context.TicketGatheredCount > 0 ? 1 : 0;
        goMileStone.SetActive(context.TicketGatheredCount > 0);
        if (context.TicketGatheredCount > 0)
        {
            for (int i = 0; i < goMileStoneTickets.Length; i++)
            {
                var go = goMileStoneTickets[i];
                go.SetActive(i == context.EnterInfo.CurrentChallengeInfo.PropType - PropType.Ticket_1);
            }
            txtMileStoneTicketCount.text = $"{context.TicketGatheredCount}";
        }

        var stageId = context.EnterInfo.StageInfo.StageId;
        if (stageId >= SpecOptionDict.LockStageWinningStreak)
        {
            var winStreak = UserDataManager.Instance.GetBasicData().WinStreak;
            var maxWinningStreak = SpecDataManager.Instance.SpecStreak.All.Max(x => x.streak_step);
            winStreak = Mathf.Clamp(winStreak, 0, maxWinningStreak);
            iconCount += winStreak > 0 ? 1 : 0;
            goWinningStreak.SetActive(winStreak > 0);
            for (var i = 0; i < goWinningStreakBoxs.Count; i++)
            {
                goWinningStreakBoxs[i].SetActive(i + 1 == winStreak);
            }
        }
        else
        {
            goWinningStreak.SetActive(false);
        }
    }

    public async void OnClickGoToLobby()
    {
        var stageData = UserDataManager.Instance.GetStageData();
        stageData.FailStage();
        
        bool isUseHeart = context.EnterInfo.IsInfHeart;
        
        
        // await BattleDataBase.DoAfaterFailStage(false);
        //
        // CompetitionManager.Inst.TryShowCompetitionPopup();
        //
        // await UniTask.WaitUntil(() => !PopupManager.IsOpened(ePopupType.COMPETITION) && !PopupManager.IsOpened(ePopupType.COMPETITION_REWARD));
        //
        // OnGoToLobby.Dispatch();
        // Hide();
        //
        // WholeMart.InGame.InGameManager.Inst.Context.SendAppEventStageEnd("exit", eFailType.QUIT);
        // WholeMart.InGame.InGameManager.Inst.EndScene();
    }
}
