
namespace WholeMart.InGame.Tutorial
{
    public class TutorialSorting : TutorialBase
    {
        public TutorialSorting(InGameTutorial inGameTutorial) : base(inGameTutorial, null)
        {
            TutorialType = InGameTutorial.TutorialType.Sorting;
        }

        public override void StartTutorial()
        {
            // PopupManager.Show(ePopupType.TUTORIAL_ORDER).ContinueWith(x => x.AddInstantCloseAction(InGameTutorial.FinishTutorial));
            SoundManager.PlaySFX("sfx_show_tutorial");
            InGameTutorial.FinishTutorial();
            IsDone = true;
        }

        public override void Kill() { }
    }
}
