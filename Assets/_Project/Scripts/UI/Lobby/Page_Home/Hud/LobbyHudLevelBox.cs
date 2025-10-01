using System.Linq;
using System.Threading;
using Cysharp.Text;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WholeMart.UI
{
    public class LobbyHudLevelBox : LobbyHudBase
    {
        [SerializeField] private TMP_Text text;
        [SerializeField] private Image gauge;
        [SerializeField] private float min = 0.17f;
        [SerializeField] private float max = 0.83f;
        [SerializeField] private UIFlyToTargetCurved levelEarnEffect;

        private void Awake()
        {
            UserAssetDataContainer.OnAssetDataChanged += OnAssetDataChanged;
            UpdateHud();
        }

        private void OnDestroy()
        {
            UserAssetDataContainer.OnAssetDataChanged -= OnAssetDataChanged;
        }

        private void OnAssetDataChanged(AssetType assetType)
        {
            if (assetType != AssetType.LevelBoxPoint)
                return;

            UpdateHud();
        }

        public override bool IsNeedToShowEnterFlow()
        {
            var assetData = UserDataManager.Instance.GetAssetData();
            var unclaimedPoint = assetData.GetAssetExtraLow(AssetType.LevelBoxPoint);
            return unclaimedPoint > 0;
        }
        
        public override async Awaitable ShowEnterFlow(CancellationToken token)
        {
            RunLevelEarnEffect(token).Forget();
            await Awaitable.WaitForSecondsAsync(0.2f, token);
        }
        
        private async Awaitable RunLevelEarnEffect(CancellationToken token)
        {
            levelEarnEffect.gameObject.SetActive(true);
            levelEarnEffect.SetTarget(GetComponent<RectTransform>());
            levelEarnEffect.Launch();
            await Awaitable.WaitForSecondsAsync(0.5f, token);
            var assetData = UserDataManager.Instance.GetAssetData();
            assetData.SetExtraLow(AssetType.LevelBoxPoint, 0);
        }

        private void UpdateHud()
        {
            var assetData = UserDataManager.Instance.GetAssetData();
            var step = assetData.GetAssetExtraHigh(AssetType.LevelBoxPoint);
            var point = assetData.GetAssetAmount(AssetType.LevelBoxPoint) - assetData.GetAssetExtraLow(AssetType.LevelBoxPoint);
            var spec = SpecDataManager.Instance.GetSpecBoxByBoxStep(AssetType.LevelBoxPoint, step);
            text.text = ZString.Format("{0}/{1}", point, spec.need_asset_value);
            var unit = (max - min) / spec.need_asset_value;
            var fillAmount = unit * point + min;
            gauge.fillAmount = Mathf.Clamp01(fillAmount);
        }

        public void OnClick()
        {
            SceneUILayerManager.Instance.PushUILayerAsync<PopupLevelBox>().Forget();
        }
    }

}
