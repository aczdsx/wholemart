
using Cysharp.Text;
using WholeMart;

public enum Difficulty
{
    None = 0,
    Normal = 1,
    Hard = 2,
    VeryHard = 3,
}

public enum eItem
{
    NONE = 0,
    GOLD = 100001,
    HEART = 100002,
    ITEM_SMALLIZE = 110001,
    ITEM_NAVIGATION = 110002,
    ITEM_STOPWATCH = 110003,
    ITEM_SPEEDUP = 110004,
    BOOST_TIMEUP = 120001,
    BOOST_SIZEUP = 120002,
    WINNING_STREAK = 130001,
    ATTENDANCE_INFO = 130002,
    INDIVIDUAL_COMPETITION_INFO = 130003,
    MILESTONE_INFO = 130004,
    RACE_INFO = 130005,
    VIDEO_BONUS_INFO = 130006,
    STAR_RACE_INFO = 130007,
    STAGE_SCORE = 200001,
    BUFF_INF_HEART_00_15 = 300101,
    BUFF_INF_HEART_00_30 = 300102,
    BUFF_INF_HEART_01_00 = 300103,
    BUFF_INF_HEART_02_00 = 300104,
    BUFF_INF_HEART_04_00 = 300105,
    BUFF_INF_HEART_06_00 = 300106,
    BUFF_INF_HEART_12_00 = 300107,
    BUFF_INF_HEART_24_00 = 300108,
    BUFF_INF_HEART_48_00 = 300109,
    BUFF_INF_HEART_100_00 = 300110,
    BUFF_INF_BOOST_TIME_00_15 = 300201,
    BUFF_INF_BOOST_TIME_00_30 = 300202,
    BUFF_INF_BOOST_TIME_01_00 = 300203,
    BUFF_INF_BOOST_TIME_02_00 = 300204,
    BUFF_INF_BOOST_TIME_04_00 = 300205,
    BUFF_INF_BOOST_TIME_06_00 = 300206,
    BUFF_INF_BOOST_TIME_12_00 = 300207,
    BUFF_INF_BOOST_TIME_24_00 = 300208,
    BUFF_INF_BOOST_TIME_48_00 = 300209,
    BUFF_INF_BOOST_TIME_100_00 = 300210,
    BUFF_INF_BOOST_SIZE_00_15 = 300301,
    BUFF_INF_BOOST_SIZE_00_30 = 300302,
    BUFF_INF_BOOST_SIZE_01_00 = 300303,
    BUFF_INF_BOOST_SIZE_02_00 = 300304,
    BUFF_INF_BOOST_SIZE_04_00 = 300305,
    BUFF_INF_BOOST_SIZE_06_00 = 300306,
    BUFF_INF_BOOST_SIZE_12_00 = 300307,
    BUFF_INF_BOOST_SIZE_24_00 = 300308,
    BUFF_INF_BOOST_SIZE_48_00 = 300309,
    BUFF_INF_BOOST_SIZE_100_00 = 300310,
    BUFF_MULT_MILESTONE_00_15 = 310001,
    BUFF_MULT_MILESTONE_00_30 = 310002,
    BUFF_MULT_MILESTONE_01_00 = 310003,
    BUFF_HEART_MAX_SEASONPASS = 320001,
    BOX_SEASONPASS_1 = 400001,
    BOX_SEASONPASS_2 = 400002,
    BOX_SEASONPASS_3 = 400003,
    BOX_SEASONPASS_PREMIUM_1 = 410001,
    BOX_SEASONPASS_PREMIUM_2 = 410002,
    BOX_SEASONPASS_PREMIUM_3 = 410003,
    BOX_VIDEOBONUS_1 = 411001,
    BOX_VIDEOBONUS_2 = 411002,
    BOX_VIDEOBONUS_PREMIUM_1 = 411011,
    BOX_VIDEOBONUS_PREMIUM_2 = 411012,
    BOX_SUPERBUNNY_20 = 412001,
    BOX_SUPERBUNNY_25 = 412002,
    BOX_SUPERBUNNY_35 = 412003,
    BOX_SUPERBUNNY_45 = 412004,
    BOX_SUPERBUNNY_60 = 412005,
    MISSIONCENTER_REWARD_1 = 413001,
    MISSIONCENTER_REWARD_2 = 413002,
    MISSIONCENTER_REWARD_3 = 413003,
    MISSIONCENTER_REWARD_4 = 413004,
    MISSIONCENTER_REWARD_5 = 413005,
    CARNIVAL_REWARD_1 = 414001,
    CARNIVAL_REWARD_2 = 414002,
    CARNIVAL_REWARD_3 = 414003,
    CARNIVAL_REWARD_4 = 414004,
    SEVEN_ATTENDANCE_PROGRESS_1 = 415001,
    SEVEN_ATTENDANCE_PROGRESS_2 = 415002,
    SEVEN_ATTENDANCE_PROGRESS_3 = 415003,
    SEVEN_ATTENDANCE_PROGRESS_4 = 415004,
    BENEFIT_SEASONPASS = 500001,
    BENEFIT_AD_REMOVE = 500002,
    BENEFIT_VIDEOBONUS_AD_SKIP = 500003,
    USER_DATA_INFO = 9000001,
    USER_DATA_STAGE = 9000002,
    USER_DATA_PERIODIC = 9000003,
    USER_DATA_SHOP = 9000004,
    USER_DATA_EVENT_SCHEDULE = 9000005,
    USER_DATA_SEASON_PASS = 9000006,
    USER_DATA_MILESTONE = 9000007,
    USER_DATA_COMPETITION = 9000008,
    USER_DATA_ATTENDANCE = 9000009,
    USER_DATA_TUTORIAL = 9000010,
    USER_DATA_JETPACK = 9000011,
    USER_DATA_RACE = 9000012,
    USER_DATA_VIDEOBONUSE = 9000013,
    USER_DATA_QUEST = 9000014,
    USER_DATA_MISSIONCENTER = 9000015,
    USER_DATA_STAR_RACE = 9000016,
    USER_DATA_TEAM = 9000017,
    USER_DATA_TEAMGOAL = 9000018,
    USER_DATA_CARNIVAL = 9000019,
}

public enum FailType
{
    
}

public static class SpecEnumExtensions
{
        
    public static string GetPropPrefabPath(this PropType propType)
    {
        return propType switch
        {
            PropType.Booster_Rocket => "Item/Booster_rocket.prefab",
            PropType.Booster_Rocket_AD => "Item/Booster_rocket_AD.prefab",
            PropType.Booster_Time => "Item/Booster_time_new.prefab",
            PropType.Ticket_3 => "Item/Collection_blue.prefab",
            PropType.Ticket_2 => "Item/Collection_green.prefab",
            PropType.Ticket_4 => "Item/Collection_purple.prefab",
            PropType.Ticket_1 => "Item/Collection_red.prefab",
            _ => ZString.Format("Props/{0}.prefab", propType),
        };
    }
    
    public static string GetThumbnailPath(this PropType propType)
    {
        return propType switch
        {
            PropType.Booster_Rocket => "Item/thumbnail_booster_rocket.png",
            PropType.Booster_Rocket_AD => "Item/thumbnail_booster_rocket_ad.png",
            PropType.Booster_Time => "Item/thumbnail_booster_time.png",
            PropType.Ticket_3 => "Item/thumbnail_collection_blue.png",
            PropType.Ticket_2 => "Item/thumbnail_collection_green.png",
            PropType.Ticket_4 => "Item/thumbnail_collection_purple.png",
            PropType.Ticket_1 => "Item/thumbnail_collection_red.png",
            _ => ZString.Format("Props/thumbnail_{0}.png", propType.ToString().ToLower()),
        };
    }
}