using System.Collections.Generic;
using Cysharp.Text;
using TMPro;
using UnityEngine;
using WholeMart.InGame;

namespace WholeMart.UI
{
    public class LevelFail_Step2 : MonoBehaviour
    {
        [SerializeField] private GameObject goHeartIcon;
        [SerializeField] private GameObject goMileStone;
        [SerializeField] private SimpleSwapper goMileStoneTicket;
        [SerializeField] private TMP_Text txtMileStone;
        [SerializeField] private GameObject goWinningStreak;
        [SerializeField] private List<GameObject> goWinningStreaks;
        
        public void UpdateUI(InGameContext context)
        {
            var loseItems = InGameLoseItem.GetLoseItems(context);
            
            goHeartIcon.SetActive(loseItems.Exists(x => x.item == InGameLoseItemType.HEART));
            var mileStoneItem = loseItems.Find(x => x.item == InGameLoseItemType.MILESTONE);
            var hasMileStone = mileStoneItem.count > 0;
            goMileStone.SetActive(hasMileStone);
            if (hasMileStone)
            {
                goMileStoneTicket.Swap(SimpleSwapType.Custom_0 + (context.EnterInfo.CurrentChallengeInfo.PropType - PropType.Ticket_1));
                txtMileStone.SetText(mileStoneItem.count);
            }

            var streakItem = loseItems.Find(x => x.item == InGameLoseItemType.WINNING_STREAK);
            var hasStreak = streakItem.count > 0;
            goWinningStreak.SetActive(hasStreak);
            for (int i = 0; i < goWinningStreaks.Count; i++)
            {
                goWinningStreaks[i].SetActive(i == streakItem.count - 1);
            }
        }
    }
}
