using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CookApps.SpecData;
using RabbitDog;

namespace WholeMart
{
    public partial class SpecDataManager : SingletonMonoBehaviour<SpecDataManager>
    {        
        public void LoadData()
        {
            LoadFromResource();
        }
        
        public SpecOption GetOption(string key)
        {
            return SpecOption.Get(key);
        }
        
        #region TWinningStreak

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

        #endregion

    }
}
