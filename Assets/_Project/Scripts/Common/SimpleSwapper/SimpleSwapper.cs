using System.Collections.Generic;
using RabbitDog;

public enum SimpleSwapType
{
    Normal = 0,
    Disabled = 1,
    
    Max = 2,
    LimitedMax = 3,
    
    
    Grade_Common = 10,
    Grade_Uncommon = 11,
    Grade_Rare = 12,
    Grade_Epic = 13,
    Grade_Legendary = 14,
    Grade_Mythical = 15,
    
    Stat_Decrease = 20,
    Stat_Increase = 21,
    
    OtherRanking = 22,
    MyRanking = 23,

    NormalMonster = 24,
    EliteMonster = 25,
    BossMonster = 26,
    Rank_Gold = 27,
    Rank_Silver = 28,
    Rank_Bronze = 29,

    LevelPass_Slot_Odd = 30,
    LevelPass_Slot_Even = 31,
    
    MapType_0 = 40,
    MapType_1 = 41,
    MapType_2 = 42,
    MapType_3 = 43,
    MapType_4 = 44,
    MapType_5 = 45,
    MapType_6 = 46,
    MapType_7 = 47,
    MapType_8 = 48,
    MapType_9 = 49,
    
    Star_0 = 60,
    Star_1 = 61,
    Star_2 = 62,
    Star_3 = 63,
    
    SmithEnergy = 80,
    AwakeningStone = 81,
    HeroExp =82,
    TranscendStone = 83,
    Guardian = 84,
    
    
    Human= 90,
    Magical= 91,
    Animal= 92,
    Mechanical= 93,
    Elemental= 94,
    
    
    Statue_1= 120,
    Statue_2= 121,
    Statue_3= 122,
    Statue_4= 123,
    
    
    Weapon = 140,
    Helmet= 141,
    Armor= 142,
    Accessory= 143,
    Potion = 144,
    
    Position_Melee = 151,
    Position_Projectile = 152,
    Position_AoE = 153,
    Position_Tank = 154,
    Position_Support = 155,
    
    Custom_0 = 200,
    Custom_1 = 201,
    Custom_2 = 202,
    Custom_3 = 203,
    Custom_4 = 204,
    Custom_5 = 205,
    Custom_6 = 206,
    Custom_7 = 207,
    Custom_8 = 208,
    Custom_9 = 209,
    Custom_10 = 210,
}

public abstract class SimpleSwapper : CachedMonoBehaviour
{
    public abstract void Swap(SimpleSwapType swapType);
}

public static class SimpleSwapperExtensions
{
    public static void Swap(this IReadOnlyList<SimpleSwapper> swappers, SimpleSwapType swapType)
    {
        for (var i = 0; i < swappers.Count; i++)
        {
            swappers[i].Swap(swapType);
        }
    }
}