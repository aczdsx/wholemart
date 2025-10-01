using System;
using System.Collections.Generic;
using MemoryPack;

namespace WholeMart
{
    [MemoryPackable]
    public sealed partial class UserTutorialData
    {
        public List<int> _completedTutorials = new ();
    }
    
    public class UserTutorialDataContainer : UserDataContainerBase<UserTutorialData>
    {
        public override string PreferenceKey => "UserTutorialData";

        public bool IsCompleted(int tutorialId)
        {
            return data._completedTutorials.Contains(tutorialId);
        }
        
        public void CompleteTutorial(int tutorialId)
        {
            if (!data._completedTutorials.Contains(tutorialId))
            {
                data._completedTutorials.Add(tutorialId);
                isDirty = true;
            }
        }
    }
}
