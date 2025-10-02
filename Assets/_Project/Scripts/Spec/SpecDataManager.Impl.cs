using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CookApps.SpecData;
using RabbitDog;
using UnityEngine;

namespace WholeMart
{
    public partial class SpecDataManager : SingletonMonoBehaviour<SpecDataManager>
    {
        private Dictionary<int, List<SpecChallenge>> _dataDicByChallengeId = null;

        public SpecOption GetOption(string key)
        {
            return SpecOption.Get(key);
        }
        
        public SpecStreak GetByWinningStreak(int winningStreak)
        {
            for (var i = 0; i < SpecStreak.All.Count; i++)
            {
                if (SpecStreak.All[i].streak_step == winningStreak)
                {
                    return SpecStreak.All[i];
                }
            }

            return null;
        }

        private void Check_Challenge()
        {
            if (_dataDicByChallengeId != null)
                return;

            _dataDicByChallengeId = new Dictionary<int, List<SpecChallenge>>();
            for (var i = 0; i < SpecChallenge.All.Count; i++)
            {
                var spec = SpecChallenge.All[i];
                if (!_dataDicByChallengeId.TryGetValue(spec.challenge_id, out var list))
                {
                    list = new List<SpecChallenge>();
                    _dataDicByChallengeId.Add(spec.challenge_id, list);
                }

                list.Add(spec);
            }
        }
        
        public List<SpecChallenge> GetChallengeList(int challengeId)
        {
            Check_Challenge();
            if (_dataDicByChallengeId.TryGetValue(challengeId, out var list))
                return list;
            return null;
        }

        public int GetTotalChallengeTypeCount()
        {
            Check_Challenge();
            return _dataDicByChallengeId.Count;
        }
        
        public SpecShop GetSpecShopByProductId(string productId)
        {
            for (var i = 0; i < SpecShop.All.Count; i++)
            {
                if (SpecShop.All[i].product_id == productId)
                {
                    return SpecShop.All[i];
                }
            }

            return null;
        }
        
        public SpecBox GetSpecBoxByBoxStep(AssetType targetAssetType, int boxStep)
        {
            for (var i = 0; i < SpecBox.All.Count; i++)
            {
                if (SpecBox.All[i].box_type != targetAssetType)
                    continue;

                if (SpecBox.All[i].box_step == boxStep)
                {
                    return SpecBox.All[i];
                }
            }

            return null;
        }
        

        public SpecPack GetPackByStage(int stage)
        {
            for (var i = 0; i < SpecPack.All.Count; i++)
            {
                var item = SpecPack.All[i];
                if (item.stage_start <= stage && item.stage_end >= stage)
                {
                    return item;
                }
            }

            return null;
        }
    }
}
