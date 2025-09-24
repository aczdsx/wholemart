using System;
using PrimeTween;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;

namespace WholeMart.UI
{
    public enum LobbyPageType
    {
        Shop,
        Heart,
        Lobby,
        Ranking,
        Setting,
    }

    public class LobbyEnterInfo
    {
        public enum EnterState
        {
            None,
            Fail,
            Win,
        }

        public EnterState enterState;
        public int starCount;
    }
    
    [RegisterUILayer(UILayerType.Cover, "Prefabs/UI/Lobby/LobbyMainLayer.prefab")]
    [RegisterScene("Lobby", "Scenes/Lobby.unity", typeof(LobbyMainLayer))]
    public class LobbyMainLayer : UILayer
    {
        [SerializeField] private AssetReferenceGameObject lobbyEnv;
        [SerializeField] private float percentThreshold = 0.2f;
        [SerializeField] private float animDuration = 0.2f;
        [SerializeField] private RectTransform content;
        [SerializeField] private LobbyPageHolder[] pages;
        [SerializeField] private Vector2[] buttonOffsets;
        [SerializeField] private float buttonMoveDuration = 0.5f;
        [SerializeField] private MainBottomButton[] bottomButtons;
        [SerializeField] private RectTransform pageIndicator;

        private int activatePageIdx;
        public int ActivatePageIndex => activatePageIdx;
        private bool isInit;
        private int pointerId;

        private LobbyEnterInfo lobbyEnterData;
        public LobbyEnterInfo LobbyEnterData => lobbyEnterData;

        public void ClearLobbyEnterData()
        {
            lobbyEnterData = null;
        }

        public T GetPage<T>() where T : LobbyPageBase
        {
            for (var i = 0; i < pages.Length; i++)
            {
                LobbyPageBase panel = pages[i].GetPanel();
                if (panel is T page)
                {
                    return page;
                }
            }

            return null;
        }

        private int openedPanelIndex = -1;
        public bool IsTabAnimating { get; private set; } = false;
        private bool isTabOpen = false;

        

        protected override void OnPreEnter(object param)
        {
            base.OnPreEnter(param);
            EnterAsync(param).Forget();
        }
        
        private async Awaitable EnterAsync(object param)
        {
            await Awaitable.NextFrameAsync();
            pointerId = -1;
            InitializePages();
            GoTo(pages.Length / 2, false);

            if (lobbyEnv != null && lobbyEnv.RuntimeKeyIsValid())
            {
                var handle = lobbyEnv.InstantiateAsync();
                await handle.WaitUntilDone();
            }

            await SceneTransition.FadeOutAsync();
            
            var enterInfo = param as LobbyEnterInfo;
            if (enterInfo == null)
                return;
        }

        protected override void OnPostExit()
        {
            foreach (LobbyPageHolder page in pages)
            {
                page.OnOutGameExit();
            }
        }

        protected override void OnBackButton(ref bool offPrevUI)
        {
            // string[] args =
            // {
            //     "Quit Game?",
            //     "Are you really want to\nquit the game?",
            //     "Continue\nPlaying",
            //     "Quit",
            // };
            // SceneUILayerManager.Instance.PushUILayer("PopupAsk", args, btnIdx =>
            // {
            //     if ((int) btnIdx == 2)
            //     {
            //         Application.Quit();
            //     }
            // });
        }

        private void InitializePages()
        {
            for (var i = 0; i < pages.Length; i++)
            {
                LobbyPageHolder page = pages[i];
                // Initialize pages
                page.Initialize(this, i, CachedRectTr.rect.size);
            }

            Vector2 contentSize = content.sizeDelta;
            contentSize.x = pages.Length * CachedRectTr.rect.size.x;
            content.sizeDelta = contentSize;
            float firstPageWidth = pages[0].CachedRectTr.rect.width;
            content.pivot = new Vector2(firstPageWidth * 0.5f / contentSize.x, 0.5f);
        }

        public void OnBeginDrag(BaseEventData eventData)
        {
            var pointerEventData = (PointerEventData) eventData;
            pointerId = pointerEventData.pointerId;
        }

        public void OnDrag(BaseEventData eventData)
        {
            var pointerEventData = (PointerEventData) eventData;
            if (pointerEventData.pointerId != pointerId)
            {
                return;
            }

            float difference = pointerEventData.pressPosition.x - pointerEventData.position.x;
            Vector2 pos = content.anchoredPosition;
            pos.x = -pages[activatePageIdx].CachedRectTr.anchoredPosition.x - difference;
            content.anchoredPosition = pos;
            UpdatePages(this);
        }

        public void OnEndDrag(BaseEventData eventData)
        {
            var pointerEventData = (PointerEventData) eventData;
            float difference = pointerEventData.pressPosition.x - pointerEventData.position.x;
            float percentage = difference / CachedRectTr.rect.size.x;
            if (Mathf.Abs(percentage) >= percentThreshold)
            {
                int nextIndex = activatePageIdx + (int) Mathf.Sign(percentage);
                GoTo(nextIndex);
            }
            else
            {
                GoTo(activatePageIdx);
            }
        }

        public void GoTo(LobbyPageType targetPage, bool withAnim = true)
        {
            GoTo((int) targetPage, withAnim);
        }

        private Tween tween;

        private void GoTo(int targetIndex, bool withAnim = true)
        {
            targetIndex = Mathf.Clamp(targetIndex, 0, pages.Length - 1);

            activatePageIdx = targetIndex;
            // toggles[activatePageIdx].SetIsOnWithoutNotify(true);
            if (tween.isAlive)
            {
                tween.Stop();
            }
            if (withAnim)
            {
                tween = Tween.UIAnchoredPositionX(content, -pages[activatePageIdx].CachedRectTr.anchoredPosition.x, animDuration, Ease.OutCirc);
                tween.OnUpdate(this, UpdatePagesLambda);
                tween.OnComplete(this, self => { self.pages[self.activatePageIdx].OnGoTo(); });
            }
            else
            {
                Vector2 pos = content.anchoredPosition;
                pos.x = -pages[activatePageIdx].CachedRectTr.anchoredPosition.x;
                content.anchoredPosition = pos;
                UpdatePages(this);
                pages[activatePageIdx].OnGoTo();
            }

            for (var i = 0; i < bottomButtons.Length; i++)
            {
                // int offsetIdx = Mathf.Clamp(targetIndex - i, -1, 1);
                // Vector2 offset = buttonOffsets[offsetIdx + 1];
                // Tween.UIAnchoredPosition3D(bottomButtons[i].CachedRectTr, offset, buttonMoveDuration);
                
                // if (targetIndex == i)
                // {
                //     btnIcons[i].sizeDelta = new Vector2(120, 120);
                // }
                // else
                // {
                //     btnIcons[i].sizeDelta = new Vector2(94, 94);
                // }

                // btnNames[i].gameObject.SetActive(targetIndex == i);
            }
            
            for (var i = 0; i < bottomButtons.Length; i++)
            {
                bottomButtons[i].SetSelected(i == targetIndex);
            }
        }

        private static Action<LobbyMainLayer, Tween> UpdatePagesLambda => (layer, t) => UpdatePages(layer); 
        private static void UpdatePages(LobbyMainLayer self)
        {
            Vector2 contentPos = self.content.anchoredPosition;
            foreach (LobbyPageHolder page in self.pages)
            {
                page.OnDrag(contentPos, self.CachedRectTr.rect.size);
            }

            float contentPosRange = self.content.rect.width - (self.pages[0].CachedRectTr.rect.width * 0.5f) - (self.pages[^1].CachedRectTr.rect.width * 0.5f);
            float xRatio = -contentPos.x / contentPosRange;
            self.pageIndicator.anchorMin = new Vector2(xRatio, 0f);
            self.pageIndicator.anchorMax = new Vector2(xRatio, 1f);
        }

        public void OnClickBottomMenu(int toggleIdx)
        {
            GoTo(toggleIdx);
        }
    }
}
