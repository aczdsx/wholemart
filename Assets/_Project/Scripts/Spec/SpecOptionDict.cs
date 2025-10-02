using System;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using WholeMart.Common;

namespace WholeMart
{
    public static class SpecOptionDict
    {
        // USAGE EXAMPLE
        // private static List<int> inventoryCurrencyItem;
        // public static List<int> GetInventoryCurrencyItem()
        // {
        //     inventoryCurrencyItem ??= GetOptionFromSpec_IntArray("INVENTORY_CURRENCY", new int[] { 1, 2, 12 }).ToList();
        //     return inventoryCurrencyItem;
        // }
        //
        // private static int? openMidasPackage;
        // public static int OpenMidasPackage => openMidasPackage ??= GetOptionFromSpec_Int("OPEN_MIDAS_PACKAGE", 100);
        //
        // private static float?  dropNormalItemDropProb;
        // public static float DropNormalItemDropProb => dropNormalItemDropProb ??= GetOptionFromSpec_Float("DROP_NORMAL_EQUIP_ITEM_PROB", 0.01f);
        //
        // private static string  CsKrLink;
        // public static string csKrLink => CsKrLink ??= GetOptionFromSpec_String("CS_LINK", "https://playgrounds.oqupie.com/portals/2650");
        //
        // private static int[] heroUnlockUnlockGuideLevels;
        // public static int GetHeroUnlockGuideLevel(int slotIdx)
        // {
        //     heroUnlockUnlockGuideLevels ??= GetOptionFromSpec_IntArray("HERO_UNLOCK", new int[] { 10, 20, 30, 40, 50,514,1036 });
        //     return heroUnlockUnlockGuideLevels[slotIdx];
        // }
        //
        // private static float[] postMonitoringIntervals;
        // public static float[] PostMonitoringIntervals => postMonitoringIntervals ??= GetOptionFromSpec_FloatArray("POST_MONITORING_INTERVALS", new float[] { 0.5f, 1, 2, 4, 8, 15, 30, 60 });
        
        private static int? hintOpenLevel;
        public static int HintOpenLevel => hintOpenLevel ??= GetOptionFromSpec_Int("HINT_OPEN_LEVEL", 10);

        private static int? levelFailAddTime;
        public static int LevelFailAddTime => levelFailAddTime ??= GetOptionFromSpec_Int("LEVEL_FAIL_ADD_TIME", 60);

        private static int? adContinueBonusTime;
        public static int AdContinueBonusTime => adContinueBonusTime ??= GetOptionFromSpec_Int("AD_CONTINUE_BONUS_TIME", 10);

        private static float? inGameFreezeDuration;
        public static float InGameFreezeDuration => inGameFreezeDuration ??= GetOptionFromSpec_Float("IN_GAME_FREEZE_DURATION", 10f);

        private static int? hintTimeUntilHint;
        public static float HintTimeUntilHint => hintTimeUntilHint ??= GetOptionFromSpec_Int("HINT_TIME_UNTIL_HINT", 3);

        private static float? hintDuration;
        public static float HintDuration => hintDuration ??= GetOptionFromSpec_Float("HINT_DURATION", 2f);

        private static int? readyBoosterTimeAddAmount;
        public static float ReadyBoosterTimeAddAmount => readyBoosterTimeAddAmount ??= GetOptionFromSpec_Int("READY_BOOSTER_TIME_ADD_AMOUNT", 30);

        private static int? adBoosterValue;
        public static int AdBoosterValue => adBoosterValue ??= GetOptionFromSpec_Int("AD_BOOSTER_VALUE", 5);

        private static float? specialPropTimerDuration;
        public static float SpecialPropTimerDuration => specialPropTimerDuration ??= GetOptionFromSpec_Float("SPEICAL_PROP_STOPWATCH_DURATION", 5f);

        private static int? readyBoosterRocketTargetCount;
        public static int ReadyBoosterRocketTargetCount => readyBoosterRocketTargetCount ??= GetOptionFromSpec_Int("READY_BOOSTER_ROCKET_TARGET_COUNT", 3);

        private static int? adUnlockStage;
        public static int AdUnlockStage => adUnlockStage ??= GetOptionFromSpec_Int("AD_UNLOCK_STAGE", 30);

        private static int? startCoin;
        public static int StartCoin => startCoin ??= GetOptionFromSpec_Int("START_COIN", 500);

        private static int? lockPreBoosterRocket;
        public static int LockPreBoosterRocket => lockPreBoosterRocket ??= GetOptionFromSpec_Int("LOCK_PREBOOSTER_ROCKET", 5);

        private static int? lockPreBoosterTimer;
        public static int LockPreBoosterTimer => lockPreBoosterTimer ??= GetOptionFromSpec_Int("LOCK_PREBOOSTER_TIMER", 7);

        private static int? lockStageWinningStreak;
        public static int LockStageWinningStreak => lockStageWinningStreak ??= GetOptionFromSpec_Int("LOCK_STAGE_WINNING_STREAK", 3);

        private static int? lockVacuum;
        public static int UnlockVacuum => lockVacuum ??= GetOptionFromSpec_Int("LOCK_VACCUM", 3);
        private static int? lockSpring;
        public static int UnlockSpring => lockSpring ??= GetOptionFromSpec_Int("LOCK_SPRING", 5);
        private static int? lockFan;
        public static int UnlockFan => lockFan ??= GetOptionFromSpec_Int("LOCK_FAN", 7);
        private static int? lockIceGun;
        public static int UnlockIceGun => lockIceGun ??= GetOptionFromSpec_Int("LOCK_ICEGUN", 9);

        private static int? challengePeriodDay;
        public static int ChallengePeriodDay => challengePeriodDay ??= GetOptionFromSpec_Int("CHALLENGE_PERIOD_DAY", 3);

        private static int? challengeStartDate;
        public static DateTime ChallengeStartDate => (challengeStartDate ??= GetOptionFromSpec_Int("CHALLENGE_START_DATE", 0)).ToDateTime();

        private static int? heartRecoverTime;
        public static int HeartRecoverTime => heartRecoverTime ??= GetOptionFromSpec_Int("HEART_RECOVER_TIME", 1800);

        private static int? maxHeart;
        public static int MaxHeart => maxHeart ??= GetOptionFromSpec_Int("HEART_MAX_COUNT", 5);

        private static int? additionalMaxHeart;
        public static int AdditionalMaxHeart => additionalMaxHeart ??= GetOptionFromSpec_Int("ADDITIONAL_HEART_MAX_COUNT", 3);

        private static int? levelFailCost;
        public static int LevelFailCost => levelFailCost ??= GetOptionFromSpec_Int("LEVEL_FAIL_COST", 100);

        private static int? mileStoneUnlockStage;
        public static int MileStoneUnlockStage => mileStoneUnlockStage ??= GetOptionFromSpec_Int("MILESTONE_UNLOCK_STAGE", 10);

        private static string supportEmail;
        public static string SupportEmail => supportEmail ??= GetOptionFromSpec_String("support_address_mail", "wholemart_support@cookapps.com");

        private static int? lockDailyGift;
        public static int LockDailyGift => lockDailyGift ??= GetOptionFromSpec_Int("LOCK_DAILY_GIFT", 20);

        #region GetMethods
        
        private static string GetOptionFromSpec_String(string optionName, string defaultData)
        {
            var data = SpecDataManager.Instance.GetOption(optionName);
            return data?.value ?? defaultData;
        }

        private static int GetOptionFromSpec_Int(string optionName, int defaultData)
        {
            var data = SpecDataManager.Instance.GetOption(optionName);
            
            if (int.TryParse(data?.value, out var result))
                return result;

            return defaultData;
        }

        private static int[] GetOptionFromSpec_IntArray(string optionName, int[] defaultData, char separator = '|')
        {
            var data = SpecDataManager.Instance.GetOption(optionName);
            
            if (data == null)
                return defaultData;
            
            try
            {
                var arr = data.value.Split(separator, StringSplitOptions.RemoveEmptyEntries)
                    .Select(int.Parse).ToArray();
                return arr;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
            return defaultData;
        }

        private static float GetOptionFromSpec_Float(string optionName, float defaultData)
        {
            var data = SpecDataManager.Instance.GetOption(optionName);
            
            if (float.TryParse(data?.value, out var result))
                return result;

            return defaultData;
        }
        
        private static float[] GetOptionFromSpec_FloatArray(string optionName, float[] defaultData, char separator = '|')
        {
            var data = SpecDataManager.Instance.GetOption(optionName);
            
            if (data == null)
                return defaultData;
            
            try
            {
                var arr = data.value.Split(separator, StringSplitOptions.RemoveEmptyEntries)
                    .Select(float.Parse).ToArray();
                return arr;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
            return defaultData;
        }

        #endregion
    }   
}
