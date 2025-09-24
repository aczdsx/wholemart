using System;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace WholeMart.UI
{
    public class LobbyEnterInfo
    {
        public bool isCleared;
    }
    
    [RegisterUILayer(UILayerType.Cover, "Prefabs/UI/Lobby/LobbyMainLayer.prefab")]
    [RegisterScene("Lobby", "Scenes/Lobby.prefab", typeof(LobbyMainLayer))]
    public class LobbyMainLayer : UILayer, ISelectableBlocker
    {
        [SerializeField] private AssetReferenceGameObject lobbyEnv;
        [SerializeField] private MainPanelHolder[] holders;
        [SerializeField] private MainBottomButton[] bottomButtons;
        [SerializeField] private RectTransform bottomCloseNode;
        private int[] iconLeftTweenValue = { 10, -250 };
        private int[] iconRightTweenValue = { -10, 250 };
        private Tweener[] iconTweeners = new Tweener[2];

        public MainPanelHolder GetPanelHolder(int index)
        {
            return holders[index];
        }

        private int openedPanelIndex = -1;
        public bool IsTabAnimating { get; private set; } = false;
        private bool isTabOpen = false;

        

        protected override void OnPreEnter(object param)
        {
            base.OnPreEnter(param);
            EnterAsync(param).Forget();
        }
        
        protected async Awaitable EnterAsync(object param)
        {
            if (lobbyEnv != null && !lobbyEnv.RuntimeKeyIsValid())
            {
                var handle = lobbyEnv.InstantiateAsync();
                await handle.WaitUntilDone();
            }

            await SceneTransition.FadeOutAsync();
            
            var enterInfo = param as LobbyEnterInfo;
            if (enterInfo == null)
                return;
        }

        public bool IsAllowSelectable(string selectableName)
        {
            throw new NotImplementedException();
        }

        public void OnClicked(string selectableName)
        {
            throw new NotImplementedException();
        }

        public int GetPriority()
        {
            throw new NotImplementedException();
        }
    }
}
