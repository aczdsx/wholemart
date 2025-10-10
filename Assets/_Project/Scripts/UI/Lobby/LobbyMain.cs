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
    
    [RegisterUILayer(UILayerType.Cover, UILayerAddressConstants.LobbyMain)]
    [RegisterScene("Lobby", "Scenes/Lobby.unity", typeof(LobbyMain))]
    public class LobbyMain : UILayer, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private AssetReferenceGameObject lobbyEnv;
        [SerializeField] private float percentThreshold = 0.2f;
        [SerializeField] private float animDuration = 0.2f;
        [SerializeField] private RectTransform content;
        [SerializeField] private LobbyPageHolder[] pages;
        [SerializeField] private float buttonMoveDuration = 0.5f;
        [SerializeField] private MainBottomButton[] bottomButtons;
        [SerializeField] private RectTransform pageIndicator;
        [SerializeField] private GameObject blockTouchArea;

        private int activatePageIdx;
        public int ActivatePageIndex => activatePageIdx;
        private bool isInit;
        private int pointerId;

        private LobbyEnterInfo lobbyEnterInfo;
        public LobbyEnterInfo LobbyEnterInfo => lobbyEnterInfo;
        
        LobbyEnterFlowRunner flowRunner;
        
        private int touchBlockRefCount = 0;
        public void AddTouchBlockRef()
        {
            touchBlockRefCount++;
            blockTouchArea.SetActive(touchBlockRefCount > 0);
        }

        public void ReleaseTouchBlockRef()
        {
            touchBlockRefCount = Math.Max(0, touchBlockRefCount - 1);
            blockTouchArea.SetActive(touchBlockRefCount > 0);
        }

        public LobbyEnvironmentRoot LobbyEnvironmentRoot { get; private set; }

        public TopPanelBar TopPanelBar { get; private set; }

        public void ClearLobbyEnterData()
        {
            lobbyEnterInfo = null;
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
            //로비 BGM
            SoundManager.StopAll();
            SoundManager.PlayLobbyBGM();

            lobbyEnterInfo = param as LobbyEnterInfo;
            if (lobbyEnv != null && lobbyEnv.RuntimeKeyIsValid())
            {
                var handle = lobbyEnv.InstantiateAsync();
                await handle.WaitUntilDone();
                LobbyEnvironmentRoot = handle.Result.GetComponent<LobbyEnvironmentRoot>();
            }
            
            TopPanelBar = await TopPanelBar.AddToUILayer(this, TopPanelType.Coin, TopPanelType.Heart);

            pointerId = -1;
            InitializePages();
            GoTo(pages.Length / 2, false);

            await SceneTransition.FadeOutAsync();

            RunEnterFlow();
        }

        protected override void OnPreExit()
        {
            base.OnPreExit();
            TopPanelBar.AttachTo(TopPanelBar.CachedRectTr);
            flowRunner?.Clear();
        }

        protected override void OnPostExit()
        {
            foreach (LobbyPageHolder page in pages)
            {
                page.OnOutGameExit();
            }
            
            lobbyEnv.ReleaseInstance(LobbyEnvironmentRoot.gameObject);
            Destroy(LobbyEnvironmentRoot.gameObject);
            LobbyEnvironmentRoot = null;
        }

        protected override void OnBackButton(ref bool offPrevUI)
        {
        }

        private void InitializePages()
        {
            var size = CachedRectTr.rect.size;
            size.x += 2;
            for (var i = 0; i < pages.Length; i++)
            {
                LobbyPageHolder page = pages[i];
                // Initialize pages
                page.Initialize(this, i, size);
            }

            Vector2 contentSize = content.sizeDelta;
            contentSize.x = pages.Length * size.x;
            content.sizeDelta = contentSize;
            float firstPageWidth = pages[0].CachedRectTr.rect.width;
            content.pivot = new Vector2(firstPageWidth * 0.5f / contentSize.x, 0.5f);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (touchBlockRefCount > 0)
                return;

            pointerId = eventData.pointerId;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (touchBlockRefCount > 0)
                return;

            if (eventData.pointerId != pointerId)
            {
                return;
            }

            float difference = eventData.pressPosition.x - eventData.position.x;
            Vector2 pos = content.anchoredPosition;
            pos.x = -pages[activatePageIdx].CachedRectTr.anchoredPosition.x - difference;
            if (pos.x > 0)
            {
                pos.x = 0;
            }
            if (pos.x < -(content.rect.size.x - pages[^1].CachedRectTr.rect.width))
            {
                pos.x = -(content.rect.size.x - pages[^1].CachedRectTr.rect.width);
            }
            content.anchoredPosition = pos;
            UpdatePages(this);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            float difference = eventData.pressPosition.x - eventData.position.x;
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
                bottomButtons[i].SetSelected(i == targetIndex);
            }
        }

        private static Action<LobbyMain, Tween> UpdatePagesLambda => (layer, t) => UpdatePages(layer); 
        private static void UpdatePages(LobbyMain self)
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
                
        private void RunEnterFlow()
        {
            flowRunner = new LobbyEnterFlowRunner();
            flowRunner.AddFlow(new EnterFlow_WinAnimation(this));
            flowRunner.AddFlow(new EnterFlow_BoxReward(this, AssetType.LevelBoxPoint));
            flowRunner.AddFlow(new EnterFlow_BoxReward(this, AssetType.StarBoxPoint));
            flowRunner.AddFlow(new EnterFlow_ItemTutorial(this));
            flowRunner.AddFlow(new EnterFlow_PackUnlock(this));
            flowRunner.AddFlow(new EnterFlow_DailyBonus(this));
            flowRunner.StartRunFlow(() =>
            {
                ClearLobbyEnterData();
                GetPage<LobbyPage_Home>().ActivatePlayPointer();
                flowRunner = null;
            });
        }
    }
}
