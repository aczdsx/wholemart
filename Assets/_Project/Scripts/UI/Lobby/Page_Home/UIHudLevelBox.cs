// using System.Collections;
// using System.Linq;
// using TMPro;
// using UnityEngine;
// using UnityEngine.UI;
//
// namespace WholeMart.UI
// {
//     public class UIHudLevelBox : UIHudBase
//     {
//         #region field - serialized
//
//         [SerializeField] private TMP_Text text;
//         [SerializeField] private Image gauge;
//         [SerializeField] private float min = 0.17f;
//         [SerializeField] private float max = 0.83f;
//
//         #endregion
//
//
//         #region field - normal
//
//         #endregion
//
//
//         #region public
//
//         public void OnClick()
//         {
//             PopupManager.Show(ePopupType.LEVEL_BOX);
//         }
//
//         public override bool IsNeedSequence()
//         {
//             return Facade.LobbyInitLevelBox;
//         }
//
//         public override IEnumerator ShowRewardSequence()
//         {
//             if (!IsNeedSequence())
//                 yield break;
//
//             animReward.Play("LobbyIcnEvent_Levelchest_icon_ani_Add", 0, 0f);
//             yield return new WaitForSeconds(1f);
//             Facade.LobbyInitLevelBox = false;
//             UpdateHud();
//         }
//         #endregion
//
//
//         #region protected
//
//         #endregion
//
//
//         #region private
//
//         public void UpdateHud()
//         {
//             var step = PDManager.Data.Info.LevelBoxStep;
//             var spec = Facade.Spec.LevelBox.All.First(x => x.box_step == step);
//             var level = PDManager.Data.Info.LevelBoxCount - (Facade.LobbyInitLevelBox ? 1 : 0);
//             text.text = $"{level}/{spec.need_asset_value}";
//             var unit = (max - min) / spec.need_asset_value;
//             var fillAmount = unit * level + min;
//             gauge.fillAmount = Mathf.Clamp01(fillAmount);
//         }
//
//         #endregion
//
//
//         #region lifecycle
//         protected override void OnEnable()
//         {
//             base.OnEnable();
//             UpdateHud();
//         }
//
//         #endregion
//     }
//
// }
