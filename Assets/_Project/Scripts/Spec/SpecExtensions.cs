
using Cysharp.Text;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using WholeMart.InGame;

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
                AssetType.PreBooster1 => BoosterType.ReadyRocket,
                AssetType.PreBooster2 => BoosterType.ReadyTimer,
                _ => throw new ArgumentException($"Invalid asset type: {assetType}"),
            };
        }

        public static AssetType ToAssetType(this BoosterType boosterType)
        {
            return boosterType switch
            {
                BoosterType.ReadyRocket => AssetType.PreBooster1,
                BoosterType.ReadyTimer => AssetType.PreBooster2,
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
                AssetType.InGameItem1 => ItemType.Vacuum,
                AssetType.InGameItem2 => ItemType.Spring,
                AssetType.InGameItem3 => ItemType.Fan,
                AssetType.InGameItem4 => ItemType.FreezingBeam,
                _ => throw new ArgumentException($"Invalid asset type: {assetType}"),
            };
        }
        
        public static AssetType ToAssetType(this ItemType itemType)
        {
            return itemType switch
            {
                ItemType.Vacuum => AssetType.InGameItem1,
                ItemType.Spring => AssetType.InGameItem2,
                ItemType.Fan => AssetType.InGameItem3,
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
        
        public static bool IsBuffType(this AssetType assetType)
        {
            return assetType switch
            {
                AssetType.MaxHeart => true,
                AssetType.InfiniteHeart => true,
                AssetType.InfinitePreBooster1 => true,
                AssetType.InfinitePreBooster2 => true,
                _ => false,
            };
        }

        public static AssetType GetBuffTargetType(this AssetType assetType)
        {
            return assetType switch
            {
                AssetType.MaxHeart => AssetType.Heart,
                AssetType.InfiniteHeart => AssetType.Heart,
                AssetType.InfinitePreBooster1 => AssetType.PreBooster1,
                AssetType.InfinitePreBooster2 => AssetType.PreBooster2,
                _ => AssetType.None,
            };
        }

        public static TimerType GetBuffTimerType(this AssetType assetType)
        {
            return assetType switch
            {
                AssetType.MaxHeart => TimerType.IncrementHeart,
                AssetType.InfiniteHeart => TimerType.InfiniteHeartTimer,
                AssetType.InfinitePreBooster1 => TimerType.InfiniteReadyRocketTimer,
                AssetType.InfinitePreBooster2 => TimerType.InfiniteReadySandglassTimer,
                _ => TimerType.None,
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
                PropType.None => string.Empty,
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
                PropType.None => string.Empty,
                PropType.Booster_Rocket => string.Empty,
                PropType.Booster_Rocket_AD => string.Empty,
                PropType.Booster_Time => string.Empty,
                _ => ZString.Format("Textures/NonAtlas/PropIcon/{0}.png", propType.ToString().ToLower()),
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
            if (assetType.IsBuffType())
            {
                assetType = assetType.GetBuffTargetType();
            }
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
        
        public bool CanPurchase()
        {
            if (purchase_count == 0)
            {
                return true;
            }
            var userShopData = UserDataManager.Instance.GetShopData();
            var currentPurchaseCount = userShopData.GetPurchaseCount(product_id);
            return currentPurchaseCount < purchase_count;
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
        string SpriteName 
        {
            get
            {
                if (RewardType == RewardType.Asset)
                {
                    return ((AssetType)RewardId).GetSpriteName();
                }
                return null;
            }
        }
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

        private List<SpecRewardGroup> rewardGroups;
        public List<SpecRewardGroup> RewardGroups
        {
            get
            {
                CheckRewardGroups();
                return rewardGroups;
            }
        }

        private void CheckRewardGroups()
        {
            if (rewardGroups != null)
                return;
            
            rewardGroups = new List<SpecRewardGroup>();
            for (var i = 0; i < SpecDataManager.Instance.SpecRewardGroup.All.Count; i++)
            {
                var reward = SpecDataManager.Instance.SpecRewardGroup.All[i];
                if (reward.reward_group_id == RewardGroupId)
                {
                    rewardGroups.Add(reward);
                }
            }
        }
    }

    public abstract class WithSpecConsume
    {
        public abstract int ConsumeGroupId { get; }
        
        private List<SpecConsumeGroup> consumeGroups;
        public List<SpecConsumeGroup> ConsumeGroups
        {
            get
            {
                CheckConsumeGroups();
                return consumeGroups;
            }
        }

        public void CheckConsumeGroups()
        {
            if (consumeGroups != null)
                return;
            var consumes = SpecDataManager.Instance.SpecConsumeGroup.All.Where(s => s.consume_group_id == ConsumeGroupId);
            consumeGroups = consumes.ToList();
        }
    }

    public abstract class WithSpecRewardAndConsume
    {
        public abstract int RewardGroupId { get; }
        public abstract int ConsumeGroupId { get; }
        
        private List<SpecRewardGroup> rewardGroups;

        public IReadOnlyList<SpecRewardGroup> RewardGroups
        {
            get
            {
                Check();
                return rewardGroups;
            }
        }

        private List<SpecConsumeGroup> consumeGroups;
        public IReadOnlyList<SpecConsumeGroup> ConsumeGroups
        { 
            get
            {
                Check();
                return consumeGroups;
            }
        }

        private void Check()
        {
            if (rewardGroups == null)
            {
                var rewards = SpecDataManager.Instance.SpecRewardGroup.All.Where(s => s.reward_group_id == RewardGroupId);
                rewardGroups = rewards.ToList();
            }
            
            if (consumeGroups == null)
            {
                var consumes = SpecDataManager.Instance.SpecConsumeGroup.All.Where(s => s.consume_group_id == ConsumeGroupId);
                consumeGroups = consumes.ToList();
            }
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

    public partial class SpecStageInfo : IStageInfo
    {
        public int Id => stage_id;
        public int StageId => stage_id;
        public Difficulty Difficulty => difficulty;
        public int TimeLimitSec => limit_time;
        public int ComboPerOneCycle => combo_per_one_cycle;
        public int MaxCoin => 0; // max_coin;

        public int TutorialId => tutorial_id;
        public StageType StageType => StageType.Default;

        public string DisplayStageId => stage_id.ToString();

        public int[] MissionIndexList => mission_index_list;

        private List<StagePropData> stagePropList;
        public int GetStarCountByLimitTime(float limitTime)
        {
            if (limitTime > star_3_limit)
            {
                return 3;
            }
            if (limitTime > star_2_limit)
            {
                return 2;
            }

            return 1;
        }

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

    public partial class SpecChallenge : WithSpecReward
    {
        public override int RewardGroupId => reward_group_id;
    }

    public partial class SpecStreak : WithSpecReward
    {
        public override int RewardGroupId => reward_group_id;
    }
    
    public partial class SpecDailyGift : WithSpecReward
    {
        public override int RewardGroupId => reward_group_id;
    }

    public partial class SpecBonusTry : WithSpecRewardAndConsume
    {
        public override int RewardGroupId => reward_group_id;
        public override int ConsumeGroupId => consume_group_id;
        public int NeedCoin => (int)ConsumeGroups[0].consume_amount;
    }

    public partial class SpecBox
    {
        private List<SpecRewardGroup> rewardGroups;

        public IReadOnlyList<SpecRewardGroup> RewardGroups => rewardGroups ??= SpecDataManager.Instance.SpecRewardGroup.All
            .Where(s => s.reward_group_id == reward_group_id).ToList();
    }
}