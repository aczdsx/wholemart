// using System.Collections.Generic;
// using System.Linq;
// using UnityEngine;
// using WholeMart.Common;
//
// public class PopupLevelBox : PopupBase
// {
//     [SerializeField] private UICustomSlider slider;
//
//     public override void Show()
//     {
//         base.Show();
//
//         int levelBoxStep = PDManager.Data.Info.LevelBoxStep;
//         var levelBoxSpec = Facade.Spec.LevelBox.All.First(x => !x.is_ad && x.box_step == levelBoxStep);
//         var count = PDManager.Data.Info.LevelBoxCount;
//         slider.SetValue(count, levelBoxSpec.need_asset_value);
//     }
// }
