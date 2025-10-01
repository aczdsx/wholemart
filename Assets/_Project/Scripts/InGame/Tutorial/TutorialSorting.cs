
using RabbitDog.UIManagements;
using RabbitDog.Utility;

namespace WholeMart.InGame.Tutorial
{
    public class TutorialSorting : TutorialBase
    {
        public TutorialSorting(InGameTutorial inGameTutorial) : base(inGameTutorial, null)
        {
            TutorialType = InGameTutorial.TutorialType.Sorting;
        }

        public override async void StartTutorial()
        {
            var popup = await SceneUILayerManager.Instance.PushUILayerAsync<PopupTutorialOrder>();
            await popup.WaitForExit();
            SoundManager.PlaySFX("sfx_show_tutorial");
            InGameTutorial.FinishTutorial();
            IsDone = true;
        }

        public override void Kill() { }
    }
}
