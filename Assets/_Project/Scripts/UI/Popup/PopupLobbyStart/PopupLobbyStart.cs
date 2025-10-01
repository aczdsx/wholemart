using RabbitDog.UIManagements;
using RabbitDog.Utility;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using WholeMart.InGame;

namespace WholeMart.UI
{
    [RegisterUILayer(UILayerType.Popup, UILayerAddressConstants.PopupLobbyStart)]
    public class PopupLobbyStart : UILayer, ISelectableBlocker
    {
        [SerializeField] private LevelReadyView view;
        [SerializeField] private Transform finger;
        [SerializeField] private GameObject[] highlightGos;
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
            _tutorialGuideHandle = guideRef.InstantiateAsync(transform);
            
        }

        public bool IsAllowSelectable(string selectableName)
        {
            throw new System.NotImplementedException();
        }

        public void OnClicked(string selectableName)
        {
            throw new System.NotImplementedException();
        }

        public int GetPriority()
        {
            throw new System.NotImplementedException();
        }
    }
}
