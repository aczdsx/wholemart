using System;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using WholeMart.InGame.UI;

namespace WholeMart.InGame.Tutorial
{
    public class InGameTutorial : MonoBehaviour
    {
        [Serializable] public class WorldTextDialogBundle
        {
            public TMP_Text tutorialText;
            public Transform textBg;

            public void Show(string text, Vector3 position)
            {
                textBg.gameObject.SetActive(true);
                textBg.position = position;
                tutorialText.transform.position = position;
                tutorialText.text = text;
                tutorialText.ForceMeshUpdate();
                tutorialText.transform.localScale = Vector2.zero;
                Tween.Scale(tutorialText.transform, Vector2.one, 0.25f, Ease.OutBack);
            }

            public void Hide()
            {
                textBg.gameObject.SetActive(false);
            }
        }

        [Serializable] public class UITextDialogBundle
        {
            public GameObject canvasRoot;
            public Image dimmedImage;
            public TutorialDialog Dialog;
            public Button continueButton;
        }

        [Serializable] public class ObjectiveTutorialTargetsBundle
        {
            public Canvas objectiveGroup;
            public RectTransform tutorialTarget;
        }

        [Serializable] public class TimerTutorialTargetsBundle
        {
            public Canvas timer;
            public Transform tutorialTarget;
        }

        [Serializable] public class BoosterTutorialTargetsBundle
        {
            [Serializable] public class BoosterDict : SerializableDictionary<AssetType, BoosterNode> { }

            public BoosterDict boosterNodes;
            public Transform tutorialTarget;
        }

        public enum TutorialType
        {
            None,
            SelectProp = 1,
            Timer = 2,
            Booster_Vacuum = 3,
            Sorting = 4,
            Booster_Spring = 5,
            Booster_Fan = 6,
            Booster_IceGun = 7,
            Booster_AdRocket = 10,
        }

        private Canvas uiCanvas;
        [SerializeField] private Camera tutorialCamera;
        [SerializeField] private GameObject worldDimmedRoot;
        [SerializeField] private SpriteRenderer worldDimmedImage;
        [SerializeField] private WorldTextDialogBundle worldTextDialog;
        private UITextDialogBundle uiTextDialog;
        private ObjectiveTutorialTargetsBundle objectiveTutorialTargets;
        private TimerTutorialTargetsBundle timerTutorialTargets;
        [SerializeField] private BoosterTutorialTargetsBundle boosterTutorialTargets;

        TutorialBase currentTutorial;

        public Camera TutorialCamera => tutorialCamera;
        public WorldTextDialogBundle WorldTextDialog => worldTextDialog;
        public UITextDialogBundle UITextDialog => uiTextDialog;
        public SpriteRenderer WorldDimmedImage => worldDimmedImage;
        public ObjectiveTutorialTargetsBundle ObjectiveTutorialTargets => objectiveTutorialTargets;
        public TimerTutorialTargetsBundle TimerTutorialTargets => timerTutorialTargets;
        public BoosterTutorialTargetsBundle BoosterTutorialTargets => boosterTutorialTargets;

        public bool IsTutorialRunning => currentTutorial != null;

        public void PassUITutorialObjects(Canvas inGameUICanvas, UITextDialogBundle uiTextDialogBundle, ObjectiveTutorialTargetsBundle objectiveTutorialTargetsBundle, TimerTutorialTargetsBundle timerTutorialTargetsBundle)
        {
            uiCanvas = inGameUICanvas;
            uiTextDialog = uiTextDialogBundle;
            objectiveTutorialTargets = objectiveTutorialTargetsBundle;
            timerTutorialTargets = timerTutorialTargetsBundle;
            uiTextDialog.continueButton.onClick.AddListener(OnClickContinue);
        }

        private void Awake()
        {
            worldDimmedImage.gameObject.SetActive(false);
            worldTextDialog.textBg.gameObject.SetActive(false);
        }

        public void RunTutorial(InGameContext context, int tutorialId)
        {
            // Base 카메라에서 UniversalAdditionalCameraData 가져오기
            var mainCamData = InGameManager.MainCamera.GetUniversalAdditionalCameraData();
            var stack = mainCamData.cameraStack;
            if (!stack.Contains(tutorialCamera))
            {
                stack.Add(tutorialCamera);
            }
            var tutorialType = (TutorialType)tutorialId;
            currentTutorial = tutorialType switch
            {
                TutorialType.SelectProp => new TutorialSelectProp(this, context),
                TutorialType.Timer => new TutorialTimer(this, context),
                TutorialType.Booster_Vacuum => new TutorialSelectBooster(this, context, TutorialType.Booster_Vacuum),
                TutorialType.Sorting => new TutorialSorting(this),
                TutorialType.Booster_Spring => new TutorialSelectSpring(this, context),
                TutorialType.Booster_Fan => new TutorialSelectBooster(this, context, TutorialType.Booster_Fan),
                TutorialType.Booster_IceGun => new TutorialSelectBooster(this, context, TutorialType.Booster_IceGun),
                TutorialType.Booster_AdRocket => new TutorialSelectAdRocket(this, context),
                _ => null
            };

            if (currentTutorial != null)
            {
                gameObject.SetActive(true);
                currentTutorial.StartTutorial();
            }
        }

        public void OnClickContinue()
        {
            if (currentTutorial == null)
                return;
            currentTutorial.Next();
        }

        public void SetUICanvasRenderMode(RenderMode renderMode)
        {
            if (renderMode == RenderMode.WorldSpace)
                return;

            uiCanvas.renderMode = renderMode;
        }

        public void ShowWorldDimmed()
        {
            worldDimmedImage.color = new Color(0f, 0f, 0f, 0f);
            worldDimmedImage.gameObject.SetActive(true);
            Tween.Alpha(worldDimmedImage, 0.8f, 0.25f, Ease.OutQuad);
            SoundManager.PlaySFX("sfx_show_tutorial");
        }

        public void HideWorldDimmed()
        {
            Tween.Alpha(worldDimmedImage, 0f, 0.25f, Ease.InQuad).OnComplete(this, self =>
            {
                self.worldDimmedImage.gameObject.SetActive(false);
            });
        }

        public void FinishTutorial()
        {
            currentTutorial = null;
            gameObject.SetActive(false);
        }

        public void KillTutorial()
        {
            currentTutorial?.Kill();
            currentTutorial = null;
            gameObject.SetActive(false);
        }
    }
}
