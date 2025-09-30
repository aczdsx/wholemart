using System.Collections;
using System.Linq;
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

        public override bool IsNeedSequence(LobbyEnterInfo enterInfo)
        {
            return enterInfo?.enterState == LobbyEnterInfo.EnterState.Win;
        }

        public async Awaitable ShowRewardSequence(LobbyEnterInfo enterInfo)
        {
            if (!IsNeedSequence(enterInfo))
                return;

            animReward.Play("LobbyIcnEvent_Levelchest_icon_ani_Add", 0, 0f);
            await Awaitable.WaitForSecondsAsync(1f);
            UpdateHud(enterInfo);
        }

        public void UpdateHud(LobbyEnterInfo enterInfo)
        {
            var basicData = UserDataManager.Instance.GetBasicData();
            var step = basicData.LevelBoxStep;
            var spec = SpecDataManager.Instance.SpecLevelBox.All.First(x => x.box_step == step);
            var level = basicData.LevelBoxCount - (enterInfo?.enterState == LobbyEnterInfo.EnterState.Win ? 1 : 0);
            text.text = $"{level}/{spec.need_asset_value}";
            var unit = (max - min) / spec.need_asset_value;
            var fillAmount = unit * level + min;
            gauge.fillAmount = Mathf.Clamp01(fillAmount);
        }

        public void OnClick()
        {
            SceneUILayerManager.Instance.PushUILayerAsync<PopupLevelBox>().Forget();
        }
    }

}
