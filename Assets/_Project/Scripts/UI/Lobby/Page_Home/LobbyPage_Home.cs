using System;
using System.Threading;
using NUnit.Framework.Internal;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using TMPro;
using UnityEngine;
using WholeMart.Common;
using WholeMart.InGame;

namespace WholeMart.UI
{
    public class LobbyPage_Home : LobbyPageBase
    {
        [SerializeField] private SimpleSwapper[] goMileStoneBoosts;
        [SerializeField] private TMP_Text txtBileStoneBoostTime;
        [SerializeField] private LobbyPreview preview;
        [SerializeField] private GameObject goPlayPointer;
        [SerializeField] private LobbyHudBase[] huds;
        [SerializeField] private RectTransform playButton;

        private Cart cart;

        public RectTransform PlayButton => playButton;

        private void Awake()
        {
            goPlayPointer.SetActive(false);
        }

        public override void OnEnter()
        {
            base.OnEnter();
            if (cart == null)
            {
                cart = lobbyMain.LobbyEnvironmentRoot.Cart;
                preview.SetCamera(lobbyMain.LobbyEnvironmentRoot.CartCamera);
            }
            UpdateView(lobbyMain.LobbyEnterInfo, UserDataManager.Instance.GetStageData().NextStage);

            lobbyMain.TopPanelBar.AttachTo(CachedTr);
            TopPanelSingleUseHelper.Instance.GetPanel(TopPanelType.Heart).gameObject.SetActive(true);
        }
        
        public void UpdateView(LobbyEnterInfo enterInfo, int stage)
        {
            cart.SetLevel(enterInfo?.enterState == LobbyEnterInfo.EnterState.Win ? stage - 1 : stage);
            goMileStoneBoosts.Swap(TimerManager.Instance.IsRunning(TimerType.MultiplierMilestone) ? SimpleSwapType.Custom_1 : SimpleSwapType.Custom_0);
        }

        public void OnClickPlay()
        {
            var nextStage = UserDataManager.Instance.GetStageData().NextStage;
            var minStage = Mathf.Min(SpecOptionDict.LockPreBoosterRocket, SpecOptionDict.LockPreBoosterTimer);
            if (nextStage < minStage)
            {
                var result = InGameSession.MakeInGameEnterInfo(null, out var enterInfo);
                if (result == InGameSession.MakeResult.NotEnoughHeart)
                {
                    SceneUILayerManager.Instance.PushUILayerAsync<PopupHeartBuy>().Forget();
                    return;
                }

                InGameSession.StartScene(enterInfo);
            }
            else
            {
                SceneUILayerManager.Instance.PushUILayerAsync<PopupLobbyStart>().Forget();
            }
        }

        public void OnClickSetting()
        {
            SceneUILayerManager.Instance.PushUILayerAsync<PopupSetting>().Forget();
        }
        
        public void OnCartTouched()
        {
            cart.OnCartTouched();
        }
        
        public void PrepareHudWinAnimation()
        {
            foreach (var hud in huds)
            {
                hud.PrepareEnterFlow(lobbyMain);
            }
        }
        
        public async Awaitable PlayCartClearAnimation(CancellationToken token)
        {
            await cart.RunClearAnimationAsync(token);
        }
        
        public async Awaitable PlayHudWinAnimation(CancellationToken token)
        {
            foreach (var hud in huds)
            {
                if (hud.IsNeedToShowEnterFlow())
                {
                    await hud.ShowEnterFlow(token);
                }
            }
        }
        
        public void ActivatePlayPointer()
        {
            var nextStage = UserDataManager.Instance.GetStageData().NextStage;
            var minStage = Mathf.Min(SpecOptionDict.LockPreBoosterRocket, SpecOptionDict.LockPreBoosterTimer);
            if (nextStage < minStage)
            {
                goPlayPointer.SetActive(true);
            }
        }
        
        
        private float elapsedTime = 0f;
        private void Update()
        {
            if (elapsedTime >= 1f)
            {
                elapsedTime = 0f;
                UpdateTimer();
            }
            else
            {
                elapsedTime += Time.deltaTime;
            }
        }
        
        private void UpdateTimer()
        {
            var isRunning = TimerManager.Instance.IsRunning(TimerType.MultiplierMilestone);
            if (isRunning)
            {
                var endTime = TimerManager.Instance.GetEndTime(TimerType.MultiplierMilestone);
                var remaining = endTime - ServerTime.GetServerTime();
                if (goMileStoneBoosts[0].CurrentType != SimpleSwapType.Normal)
                    goMileStoneBoosts.Swap(SimpleSwapType.Normal);
                goMileStoneBoosts.Swap(SimpleSwapType.Normal);
                txtBileStoneBoostTime.text = remaining.ToLeftTimeStringHHMMSS();
            }
            else
            {
                if (goMileStoneBoosts[0].CurrentType != SimpleSwapType.Disabled)
                    goMileStoneBoosts.Swap(SimpleSwapType.Disabled);
                txtBileStoneBoostTime.text = string.Empty;
            }
        }
    }
}
