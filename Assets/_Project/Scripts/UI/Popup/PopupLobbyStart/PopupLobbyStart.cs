using RabbitDog.UIManagements;
using RabbitDog.Utility;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using WholeMart.Common;
using WholeMart.InGame;

namespace WholeMart.UI
{
    [RegisterUILayer(UILayerType.Popup, UILayerAddressConstants.PopupLobbyStart)]
    public class PopupLobbyStart : UILayer, ISelectableBlocker
    {
        [SerializeField] private LevelReadyView view;
        [SerializeField] private GameObject[] tutorialHighlightGos;
        [SerializeField] private AssetReferenceGameObject[] tutorialGuides;

        private AsyncOperationHandle<GameObject> _tutorialGuideHandle;
        private bool isRunningTutorial;
        private bool isRetryPopup;
        
        protected override void OnPreEnter(object param)
        {
            base.OnPreEnter(param);
            isRetryPopup = param is true;
            view.UpdateView(isRetryPopup);
            TopPanelBar.AddToUILayer(this, TopPanelType.Heart).Forget();
            SelectableBlockerManager.Instance.AddBlocker(this);
            CheckTutorial();
        }

        protected override void OnPreExit()
        {
            base.OnPreExit();
            SelectableBlockerManager.Instance.RemoveBlocker(this);
        }

        protected override void OnBackButton(ref bool offPrevUI)
        {
            if (isRetryPopup)
                return;
            base.OnBackButton(ref offPrevUI);
        }

        public void OnClickClose()
        {
            if (isRetryPopup)
            {
                InGameSession.EndScene(new LobbyEnterInfo { enterState = LobbyEnterInfo.EnterState.Fail }).Forget();
            }
            else
            {
                CloseThisUILayer();
            }
        }
        
        private int GetTutorialId()
        {
            var stageData = UserDataManager.Instance.GetStageData();
            var stageId = stageData.NextStage;
            if (stageId == SpecOptionDict.LockPreBoosterRocket)
            {
                return 300;
            }
            if (stageId == SpecOptionDict.LockPreBoosterTimer)
            {
                return 301;
            }
            if (stageId == 14)
            {
                return 302;
            }
            if (stageId == SpecOptionDict.LockStageWinningStreak)
            {
                return 303;
            }

            return -1;
        }
        
        private void CheckTutorial()
        {
            var tutorialData = UserDataManager.Instance.GetTutorialData();
            var tutorialId = GetTutorialId();
            if (tutorialId == -1)
                return;
            if (tutorialData.IsCompleted(GetTutorialId()))
                return;
            var guideRef = tutorialGuides[tutorialId - 300];
            if (_tutorialGuideHandle.IsValid())
                _tutorialGuideHandle.Release();
            _tutorialGuideHandle = guideRef.InstantiateAsync(transform.parent);
            isRunningTutorial = true;
        }

        public bool IsAllowSelectable(string selectableName)
        {
            if (!isRunningTutorial)
                return true;
            
            var tutorialId = GetTutorialId();
            var target = tutorialHighlightGos[tutorialId - 300];
            var button = target.GetComponent<BMButton>();
            if (button != null)
                return target.name == selectableName;
            else
                return selectableName == "Btn_HardLevelTutorial";
        }

        public void OnClicked(string selectableName)
        {
            if (!isRunningTutorial)
                return;

            var tutorialId = GetTutorialId();
            var tutorialData = UserDataManager.Instance.GetTutorialData();
            tutorialData.CompleteTutorial(tutorialId);
            _tutorialGuideHandle.Release();
            isRunningTutorial = false;
        }

        public int GetPriority() => 0;
    }
}
