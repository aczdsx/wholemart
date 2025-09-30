using System;
using MemoryPack;

namespace WholeMart
{
    [MemoryPackable]
    public sealed partial class UserStageData
    {
        #region field - serialized

        public int _clearedStage;
        public int _failStackCount;
        public int _failStackCountThisSession;
        public int _accClearCount;
        public bool _isInPlaying;
        public bool _isUseHeartInPlaying;

        #endregion
    }
    
    public class UserStageDataContainer : UserDataContainerBase<UserStageData>
    {
        public override string PreferenceKey => "UserStageData";

        public int ClearedStage => data._clearedStage;
        public int FailStackCount => data._failStackCount;
        public int FailStackCountThisSession => data._failStackCountThisSession;
        public int AccClearCount => data._accClearCount;
        public bool IsInPlaying => data._isInPlaying;
        public bool IsUseHeartInPlaying => data._isUseHeartInPlaying;
        public int MaxStage { get; private set; }
        public int NextStage { get; private set; }

        public override void InitData()
        {
            Load();
            UpdateMaxStage();
        }

        internal bool TrySetClearedStage(int stage)
        {
            data._failStackCount = 0;
            data._failStackCountThisSession = 0;
            data._isInPlaying = false;
            data._isUseHeartInPlaying = false;
            data._accClearCount++;

            bool result = false;
            if (ClearedStage < stage)
            {
                data._clearedStage = stage;
                result = true;
            }

            UpdateMaxStage();

            isDirty = true;
            return result;
        }

        internal bool FailStage()
        {
            data._failStackCount++;
            data._failStackCountThisSession++;
            data._isInPlaying = false;
            data._isUseHeartInPlaying = false;
            isDirty = true;
            return true;
        }

        internal void StartPlaying(bool isUseHeart)
        {
            data._isInPlaying = true;
            data._isUseHeartInPlaying = isUseHeart;
            isDirty = true;
        }

        internal void ResetFailStackCountThisSession()
        {
            data._failStackCountThisSession = 0;
            isDirty = true;
        }

        private void UpdateMaxStage()
        {
            MaxStage = SpecDataManager.Instance.SpecStageInfo.All[^1].StageId;
            NextStage = Math.Clamp(ClearedStage + 1, 1, MaxStage);
        }
        
        public void ForceSetStage(int stage)
        {
            data._clearedStage = stage;
            UpdateMaxStage();
            isDirty = true;
        }
    }
}
