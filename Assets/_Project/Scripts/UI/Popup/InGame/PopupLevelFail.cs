using System;
using Cysharp.Text;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using TMPro;
using UnityEngine;
using WholeMart.InGame;

namespace WholeMart.UI
{
    public abstract class PopupLevelFail : UILayer
    {
        public class PopupData
        {
            public InGameFailType failType;
            public InGameContext context;
            public Action<bool, bool> closeCallback; // 1: isRetry, 2: withAd
        }

        [SerializeField] private TMP_Text txtCost;
        [SerializeField] private GameObject goFree;
        [SerializeField] private GameObject step1Root;
        [SerializeField] private LevelFail_Step2 step2View;

        private int _step;

        protected PopupData popupData;

        protected override void OnPreEnter(object param)
        {
            base.OnPreEnter(param);
            popupData = param as PopupData;
            _step = 1;
            SoundManager.PlaySFX("sfx_stage_failure");
            txtCost.SetText(SpecOptionDict.LevelFailCost);
            step2View.UpdateUI(popupData.context);
            step1Root.SetActive(true);
            step2View.gameObject.SetActive(false);
            var basicData = UserDataManager.Instance.GetBasicData();
            goFree.SetActive(basicData.ExtraTryCount == 0);
            TopPanelBar.AddToUILayer(this, TopPanelType.Coin, TopPanelType.Heart).Forget();
        }

        protected override void OnPostExit()
        {
            base.OnPostExit();
            popupData = null;
        }

        protected override void OnBackButton(ref bool offPrevUI) { }

        /// <summary>
        /// 골드 소모 후 이어하기
        /// </summary>
        public void OnClickContinue()
        {
            var basicData = UserDataManager.Instance.GetBasicData();
            if (basicData.ExtraTryCount == 0)
            {
                basicData.AddExtraTryCount();
                popupData.closeCallback?.Invoke(true, false);
                popupData.context.SendAppEventContinue(popupData.failType, 0);
                CloseThisUILayer();
                return;
            }

            var assetData = UserDataManager.Instance.GetAssetData();
            var coin = SpecOptionDict.LevelFailCost;
            if (!assetData.UseAsset(AssetType.Coin, coin))
            {
                SceneUILayerManager.Instance.PushUILayerAsync<PopupShop>().Forget();
                return;
            }

            basicData.AddExtraTryCount();
            popupData.closeCallback?.Invoke(true, false);
            popupData.context.SendAppEventContinue(popupData.failType, coin);
            CloseThisUILayer();
            SoundManager.PlaySFX("sfx_coin_use");
        }
        
        public void OnClickExit()
        {
            var loseItems = InGameLoseItem.GetLoseItems(popupData.context);
            if (_step == 1 && loseItems.Count > 0)
            {
                _step = 2;
                step1Root.SetActive(false);
                step2View.UpdateUI(popupData.context);
                step2View.gameObject.SetActive(true);
                return;
            }

            ExitAsync().Forget();
        }
        
        private async Awaitable ExitAsync()
        {
            var stageId = popupData.context.EnterInfo.StageInfo.StageId;
            if (stageId == 1 || stageId == 2)
            {
                // 게임 시작 전에는 팝업을 띄우지 않고 바로 로비로 이동
                InGameSession.MakeInGameEnterInfo(null, out var enterInfo);
                InGameSession.RestartScene(enterInfo).Forget();
                return;
            }

            popupData.closeCallback?.Invoke(false, false);
            InGameSession.InGameFailProcess(popupData.context, popupData.failType);
            SceneUILayerManager.Instance.PushUILayerAsync<PopupLobbyStart>(true).Forget();
            CloseThisUILayer();
        }
    }
}