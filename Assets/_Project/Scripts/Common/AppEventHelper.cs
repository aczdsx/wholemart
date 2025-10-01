using System;
using System.Linq;
using UnityEngine;
using WholeMart;
using WholeMart.InGame;

/// <summary>
/// 앱이벤트 재사용하는 파라미터 나열 클래스
/// </summary>
public static class AppEventHelper
{
    internal static void SendAppEventStageEndForceQuit()
    {
        var stageData = UserDataManager.Instance.GetStageData();
        var result = "fail";
        var resultGrade = 0;
        var failTypeString = "ForceQuit";
        var totalTryCount = 1 + stageData.FailStackCount;
        var tryCountInSession = 1 + stageData.FailStackCountThisSession;
        var playTimeInSeconds = 0;
        var sreakBonus = UserDataManager.Instance.GetBasicData().WinStreak;
        var sreakBonusGrade = sreakBonus;
        var feverActivated = 0;
        var feverTime = 0;
        var feverBomb = 0;
        var itemSpeedUpUsed = 0;
        var itemMagnifierUsed = 0;
        var itemShrinkUsed = 0;
        var itemStopWatchUsed = 0;
        var totalItemUsed = 0;
        var continueCount = 0;
        var movesLeft = 0;
        var goalsLeftTypeCount = 0;
        var goalsLeft = 0;
        var coinEarned = 0;
        var userCoinBalance = UserDataManager.Instance.GetAssetData().GetAssetAmount(AssetType.Coin);
        var eventGoodsEarnedString = string.Empty;
        var boosterGoodsEarnedString = string.Empty;

        LogManager.STAGE_END(result, resultGrade, failTypeString, totalTryCount,
         tryCountInSession, playTimeInSeconds, sreakBonus, sreakBonusGrade,
          feverActivated, feverTime, feverBomb, itemSpeedUpUsed,
          itemMagnifierUsed, itemShrinkUsed, itemStopWatchUsed, totalItemUsed,
          continueCount, movesLeft, goalsLeftTypeCount, goalsLeft, eventGoodsEarnedString,
          boosterGoodsEarnedString, coinEarned, userCoinBalance);
    }

    internal static void SendStateInfoAppEvent()
    {
        LogManager.STATE_INFO(UserDataManager.Instance.GetAssetData().GetAssetAmount(AssetType.Coin));
    }


    internal static string GetDifficultyAppEventString(Difficulty difficulty)
    {
        switch (difficulty)
        {
            case Difficulty.Normal:
                return "0_Normal";
            case Difficulty.Hard:
                return "1_Hard";
            case Difficulty.VeryHard:
                return "2_VeryHard";
            default:
                return "0_Normal";
        }
    }

    internal static string GetFailTypeAppEventString(InGameFailType failType)
    {
        switch (failType)
        {
            case InGameFailType.None:
                return "0";
            case InGameFailType.TimeOver:
                return "TimeOut";
            case InGameFailType.FullOfSlot:
                return "SlotFull";
                return "DeathBomb";
            case InGameFailType.UserQuit:
                return "Quit";
            default:
                return "TimeOut";
        }
    }
}
