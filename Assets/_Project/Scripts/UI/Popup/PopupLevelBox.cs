using System.Linq;
using RabbitDog.UIManagements;
using UnityEngine;
using WholeMart;
using WholeMart.Common;

[RegisterUILayer(UILayerType.Popup, "Prefabs/UI/Popup/Lobby_LevelChest/PopupLevelChest.prefab")]
public class PopupLevelBox : UILayer
{
    [SerializeField] private BMSlider slider;

    protected override void OnPreEnter(object param)
    {
        base.OnPreEnter(param);
        var basicData = UserDataManager.Instance.GetBasicData();
        int levelBoxStep = basicData.LevelBoxStep;
        var levelBoxSpec = SpecDataManager.Instance.SpecLevelBox.All.First(x => x.box_step == levelBoxStep);
        var count = basicData.LevelBoxCount;
        slider.SetValue(count, levelBoxSpec.need_asset_value);
    }
}
