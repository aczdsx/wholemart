
using Cysharp.Text;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using WholeMart.InGame;

public enum FailType
{
    
}

namespace WholeMart
{
    public static class SpecEnumExtensions
    {
        public static AssetType ToAssetType(this string assetTypeStr)
        {
            if(Enum.TryParse(assetTypeStr, true, out AssetType assetType))
            {
                return assetType;
            }

            throw new ArgumentException($"Invalid asset type string: {assetTypeStr}");
        }
        
        public static BoosterType ToBoosterType(this AssetType assetType)
        {
            return assetType switch
            {
                AssetType.PreBooster1 => BoosterType.PowerCell,
                AssetType.PreBooster2 => BoosterType.TimerSuper,
                _ => throw new ArgumentException($"Invalid asset type: {assetType}"),
            };
        }

        public static AssetType ToAssetType(this BoosterType boosterType)
        {
            return boosterType switch
            {
                BoosterType.PowerCell => AssetType.PreBooster1,
                BoosterType.TimerSuper => AssetType.PreBooster2,
                _ => throw new ArgumentException($"Invalid booster type: {boosterType}"),
            };
        }
        
        public static PropType ToPropType(this BoosterType boosterType)
        {
            return boosterType switch
            {
                BoosterType.Rocket => PropType.Booster_Rocket,
                BoosterType.Timer => PropType.Booster_Time,
                _ => throw new ArgumentException($"Invalid booster type: {boosterType}"),
            };
        }

        public static ItemType ToItemType(this AssetType assetType)
        {
            return assetType switch
            {
                AssetType.InGameItem1 => ItemType.Magnet,
                AssetType.InGameItem2 => ItemType.PopSlot,
                AssetType.InGameItem3 => ItemType.ShineObject,
                AssetType.InGameItem4 => ItemType.FreezingBeam,
                _ => throw new ArgumentException($"Invalid asset type: {assetType}"),
            };
        }
        
        public static AssetType ToAssetType(this ItemType itemType)
        {
            return itemType switch
            {
                ItemType.Magnet => AssetType.InGameItem1,
                ItemType.PopSlot => AssetType.InGameItem2,
                ItemType.ShineObject => AssetType.InGameItem3,
                ItemType.FreezingBeam => AssetType.InGameItem4,
                _ => throw new ArgumentException($"Invalid item type: {itemType}"),
            };
        }

        public static bool HasEarnBuffType(this AssetType assetType)
        {
            return assetType switch
            {
                AssetType.Coin => true,
                _ => false,
            };
        }
        
        public static bool HasSpendBuffType(this AssetType assetType)
        {
            return assetType switch
            {
                AssetType.Heart => true,
                AssetType.PreBooster1 => true,
                AssetType.PreBooster2 => true,
                _ => false,
            };
        }
        
        public static bool IsChallengeAssetType(this AssetType assetType)
        {
            return assetType switch
            {
                AssetType.ChallengeCollection1 => true,
                AssetType.ChallengeCollection2 => true,
                AssetType.ChallengeCollection3 => true,
                AssetType.ChallengeCollection4 => true,
                _ => false,
            };
        }
        
        public static bool IsBoosterType(this AssetType assetType)
        {
            return assetType switch
            {
                AssetType.PreBooster1 => true,
                AssetType.PreBooster2 => true,
                _ => false,
            };
        }
        
        public static bool IsInGameItemType(this AssetType assetType)
        {
            return assetType switch
            {
                AssetType.InGameItem1 => true,
                AssetType.InGameItem2 => true,
                AssetType.InGameItem3 => true,
                AssetType.InGameItem4 => true,
                _ => false,
            };
        }
        
        public static string GetPropPrefabPath(this PropType propType)
        {
            return propType switch
            {
                PropType.Booster_Rocket => "Prefabs/Prop_Special/Booster_rocket.prefab",
                PropType.Booster_Rocket_AD => "Prefabs/Prop_Special/Booster_rocket_AD.prefab",
                PropType.Booster_Time => "Prefabs/Prop_Special/Booster_time_new.prefab",
                PropType.Ticket_3 => "Prefabs/Prop_Special/Collection_blue.prefab",
                PropType.Ticket_2 => "Prefabs/Prop_Special/Collection_green.prefab",
                PropType.Ticket_4 => "Prefabs/Prop_Special/Collection_purple.prefab",
                PropType.Ticket_1 => "Prefabs/Prop_Special/Collection_red.prefab",
                _ => ZString.Format("Prefabs/Prop_Normal/{0}.prefab", propType),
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
        
        public static string GetSpriteName(this PropType propType)
        {
            return $"1_{propType.ToString()}";
        }
        
        public static string GetLocalizedName(this AssetType assetType)
        {
            return LocalizationManager.Instance.GetString(ZString.Format("AssetName_{0}", assetType));
        }
        
        public static string GetSpriteName(this AssetType assetType)
        {
            var all = SpecDataManager.Instance.SpecAssetInfo.All;
            SpecAssetInfo spec = null;
            for (var i = 0; i < all.Count; i++)
            {
                var s = all[i];
                if (s.asset_type == assetType)
                {
                    spec = s;
                    break;
                }
            }
            return spec?.sprite_name ?? string.Empty;
        }
    }

    // public partial class ServerShopConsume
    // {
    //     public AssetType ConsumeAssetType => ItemIdToData.Name.ToAssetType();
    // }

    // public partial class ServerShop : IInAppPurchase
    // {
    //     private string _localizedPriceFromMarket;
    //
    //     public string LocalizedPrice
    //     {
    //         get
    //         {
    //             if (string.IsNullOrEmpty(_localizedPriceFromMarket))
    //                 _localizedPriceFromMarket = ZString.Format("$${0}", Price.ToString("F2"));
    //             return _localizedPriceFromMarket;
    //         }
    //     }
    //     
    //     public void SetLocalizedPriceFromMarket(string localizedPrice)
    //     {
    //         _localizedPriceFromMarket = localizedPrice;
    //     }
    //
    //     public string IapProductId => ProductId;
    // }
    //
    // public partial class ServerPriceTemplate
    // {
    //     
    // }

    public partial class SpecShop : WithSpecReward, IInAppPurchase
    {
        public override int RewardGroupId => reward_group_id;
        public int ShopId => id;
        public string IapProductId => product_id;
        
        private string _localizedPriceFromMarket;
        public string LocalizedPrice
        {
            get
            {
                if (string.IsNullOrEmpty(_localizedPriceFromMarket))
                    _localizedPriceFromMarket = ZString.Format("${0}", price.ToString("F2"));
                return _localizedPriceFromMarket;
            }
        }
        
        public void SetLocalizedPriceFromMarket(string localizedPrice)
        {
            _localizedPriceFromMarket = localizedPrice;
        }
    }

    public interface IInAppPurchase
    {
        public int ShopId { get; }
        public string IapProductId { get; }
        string LocalizedPrice { get; }

        void SetLocalizedPriceFromMarket(string localizedPrice);
    }

    public interface IReward
    {
        public RewardType RewardType { get; }
        public int RewardId { get; }
        public long RewardAmount { get; }
    }

    public interface IAsset
    {
        public AssetType AssetType { get; }
        public long AssetAmount { get; }
    }

    public interface ICost
    {
        public AssetType CostAssetType { get; }
        public long CostAmount { get; }
    }

    public abstract class WithSpecReward
    {
        public abstract int RewardGroupId { get; }
        
        public List<SpecRewardGroup> RewardGroups { get; private set; }

        public void PostProcess()
        {
            var rewards = SpecDataManager.Instance.SpecRewardGroup.All.Where(s => s.reward_group_id == RewardGroupId);
            RewardGroups = rewards.ToList();
        }
    }

    public abstract class WithSpecConsume
    {
        public abstract int ConsumeGroupId { get; }
        
        public List<SpecConsumeGroup> ConsumeGroups { get; private set; }

        public void PostProcess()
        {
            var consumes = SpecDataManager.Instance.SpecConsumeGroup.All.Where(s => s.consume_group_id == ConsumeGroupId);
            ConsumeGroups = consumes.ToList();
        }
    }

    public abstract class WithSpecRewardAndConsume
    {
        public abstract int RewardGroupId { get; }
        public abstract int ConsumeGroupId { get; }
        
        public List<SpecRewardGroup> RewardGroups { get; private set; }
        public List<SpecConsumeGroup> ConsumeGroups { get; private set; }

        public void PostProcess()
        {
            var rewards = SpecDataManager.Instance.SpecRewardGroup.All.Where(s => s.reward_group_id == RewardGroupId);
            RewardGroups = rewards.ToList();
            
            var consumes = SpecDataManager.Instance.SpecConsumeGroup.All.Where(s => s.consume_group_id == ConsumeGroupId);
            ConsumeGroups = consumes.ToList();
        }
    }

    public partial class SpecConsumeGroup : ICost
    {
        public AssetType CostAssetType => ConvertToAssetType();
        public long CostAmount => consume_amount;

        public AssetType ConvertToAssetType()
        {
            if (consume_type == RewardType.Asset)
                return (AssetType)consume_id;
            return AssetType.None;
        }
    }

    public partial class SpecRewardGroup : IReward
    {
        public RewardType RewardType => reward_type;
        public int RewardId => reward_id;
        public long RewardAmount => reward_amount;
    }

    public partial class SpecInstantShop : WithSpecConsume, IAsset
    {
        public ICost Cost => ConsumeGroups[0];
        public override int ConsumeGroupId => consume_group_id;
        public AssetType AssetType => asset_type;
        public long AssetAmount => amount;
        // public AssetType CostAssetType => shop_idToData.ConsumesToData[0].ConsumeAssetType;
        // public long CostAmount => shop_idToData.ConsumesToData[0].ItemCount;
    }

    public interface IStageInfo
    {
        public int Id { get; }
        public int StageId { get; }
        public Difficulty Difficulty { get; }
        public int SlotCount { get; }
        public int TimeLimitSec { get; }
        public int ComboPerOneCycle { get; }
        public int MaxCoin { get; }
        public int TutorialId { get; }
        public string MapDataResourceKey { get; }
        public StageType StageType { get; }
        public string DisplayStageId { get; }
        public int[] MissionIndexList { get; }
        public IReadOnlyList<StagePropData> StagePropList { get; }
        public float GetStarLimit(int index);
    }

    public partial class SpecStageInfo : IStageInfo
    {
        public int Id => stage_id;
        public int StageId => stage_id;
        public Difficulty Difficulty => difficulty;
        public int SlotCount => 8; // slot_count;
        public int TimeLimitSec => limit_time;
        public int ComboPerOneCycle => combo_per_one_cycle;
        public int MaxCoin => 0; // max_coin;

        public int TutorialId
        {
            get
            {
                return tutorial_id;
                // // 설정된 스테이지보다 높으면 a그룹으로 반환
                // var gameConfigMapTest = SpecDataManager.Instance.GetGameConfig<int>("abctest_level_max");
                // if(StageId > gameConfigMapTest)
                // {
                //     return tutorial_id_a;
                // }
                //
                // // CohortGroupManager.MapGroup a,b,c 테스트에 맞게 반환
                // return CohortGroupManager.MapGroup switch
                // {
                //     ConstCohortGroup.MapGroupA => tutorial_id_a,
                //     ConstCohortGroup.MapGroupB => tutorial_id_b,
                //     ConstCohortGroup.MapGroupC => tutorial_id_c,
                //     _ => tutorial_id_a
                // };
            }
        }
        public string MapDataResourceKey
        {
            get
            {
                return null;
                // // 설정된 스테이지보다 높으면 a그룹으로 반환
                // var gameConfigMapTest = SpecDataManager.Instance.GetGameConfig<int>("abctest_level_max");
                // if(StageId > gameConfigMapTest)
                // {
                //     return mapdata_resource_key;
                // }
                // // CohortGroupManager.MapGroup a,b,c 테스트에 맞게 반환
                // return $"{mapdata_resource_key}_{CohortGroupManager.MapGroup}";
            }
        }
        public StageType StageType => StageType.Default;

        public string DisplayStageId => stage_id.ToString();
        // public List<SpecComboBoosterSet> ComboBoosterSetList { get; set; }

        public int[] MissionIndexList => mission_index_list;

        private List<StagePropData> stagePropList;
        public IReadOnlyList<StagePropData> StagePropList
        {
            get
            {
                if (stagePropList != null)
                {
                    return stagePropList;
                }

                stagePropList = new List<StagePropData>();
                for (var i = 0; i < 20; i++)
                {
                    FieldInfo typeField = typeof(SpecStageInfo).GetField($"prop_type_{i}");
                    if (typeField == null)
                    {
                        break;
                    }

                    typeField.GetValue(this);
                    FieldInfo countField = typeof(SpecStageInfo).GetField($"prop_count_{i}");
                    var propCount = (int) countField.GetValue(this);
                    if (propCount == 0)
                    {
                        continue;
                    }

                    stagePropList.Add(new StagePropData((PropType) typeField.GetValue(this), propCount));
                }

                return stagePropList;
            }
        }
        
        public float GetStarLimit(int index)
        {
            if (index == 0)
            {
                return star_3_limit;
            }
            
            if (index == 1)
            {
                return star_2_limit;
            }

            return 0;
        }
    }

    public partial class SpecLeagueStageInfo : IStageInfo
    {
        public int Id => id;
        public int StageId => stage_idToData.StageId;
        public Difficulty Difficulty => stage_idToData.Difficulty;
        public int SlotCount => 8;//stage_idToData.slot_count;
        public int TimeLimitSec => stage_idToData.TimeLimitSec - 10;
        public int ComboPerOneCycle => stage_idToData.ComboPerOneCycle;
        public int MaxCoin => stage_idToData.MaxCoin;
        public int TutorialId => 0;
        public string MapDataResourceKey => stage_idToData.MapDataResourceKey;
        public StageType StageType => StageType.League;
        public string DisplayStageId => "??";
        public int[] MissionIndexList => stage_idToData.mission_index_list;
        public IReadOnlyList<StagePropData> StagePropList => null;
        public float GetStarLimit(int index)
        {
            return 0;
        }
    }

    public partial class SpecChallenge : WithSpecReward
    {
        public override int RewardGroupId => reward_group_id;
    }

    public partial class SpecStreak : WithSpecReward
    {
        public override int RewardGroupId => reward_group_id;
    }

    public partial class SpecBonusTry : WithSpecRewardAndConsume
    {
        public override int RewardGroupId => reward_group_id;
        public override int ConsumeGroupId => consume_group_id;
        public int NeedCoin => (int)ConsumeGroups[0].consume_amount;
    }

    public partial class SpecLevelBox
    {
        public IReward[] RewardGroups => SpecDataManager.Instance.SpecRewardGroup.All
            .Where(s => s.reward_group_id == reward_group_id)
            .ToArray<IReward>();
    }

    public partial class SpecColorBox
    {
        public IReward[] RewardGroups => SpecDataManager.Instance.SpecRewardGroup.All
            .Where(s => s.reward_group_id == reward_group_id)
            .ToArray<IReward>();
    }

    public partial class SpecDecorate
    {
        public IReward[] RewardGroups => SpecDataManager.Instance.SpecRewardGroup.All
            .Where(s => s.reward_group_id == reward_group_id)
            .ToArray<IReward>();
    }
}