using System.Collections.Generic;
using System.Linq;
using RabbitDog.UIManagements;
using UnityEngine;
using WholeMart;

[RegisterUILayer(UILayerType.Modal, "Prefabs/UI/Popup/PopupWinningStreakInfo.prefab")]
public class PopupWinningStreakInfo : UILayer
{
    [SerializeField] private List<GameObject> goChecks;

    protected override void OnPreEnter(object param)
    {
        base.OnPreEnter(param);
        UpdateView();
    }

    public void OnClickStart()
    {
        SceneUILayerManager.Instance.PopUILayer(this);
    }
    
    private void UpdateView()
    {
        var winStreak = UserDataManager.Instance.GetBasicData().WinStreak;
        var maxWinningStreak = SpecDataManager.Instance.SpecStreak.All.Max(x => x.streak_step);
        winStreak = Mathf.Clamp(winStreak, 0, maxWinningStreak);

        foreach (var go in goChecks)
        {
            var idx = goChecks.IndexOf(go);
            go.SetActive(idx + 1 == winStreak);
        }
    }
}
