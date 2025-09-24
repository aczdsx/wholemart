
using Cysharp.Text;
using WholeMart;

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