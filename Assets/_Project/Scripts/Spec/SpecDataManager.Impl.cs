using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CookApps.SpecData;
using RabbitDog;

namespace WholeMart
{
    public partial class SpecDataManager : SingletonMonoBehaviour<SpecDataManager>
    {
        public TOption GetOption(string key)
        {
            return TOption.Get(key);
        }
        
        #region TWinningStreak

        public void GetByWinningStreak(int winningStreak, List<TWinningStreak> results)
        {
            results.Clear();
            for (var i = 0; i < TWinningStreak.All.Count; i++)
            {
                if (TWinningStreak.All[i].count == winningStreak)
                {
                    results.Add(TWinningStreak.All[i]);
                }
            }
        }

        #endregion

    }
}
