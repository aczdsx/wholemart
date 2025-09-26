using System.Collections.Generic;
using RabbitDog.UIManagements;
using UnityEngine;
using WholeMart.Common;

[RegisterUILayer(UILayerType.Popup, "Prefabs/UI/Popup/PopupDeleteAccount.prefab")]
public class PopupDeleteAccount : UILayer
{
    [SerializeField] private List<GameObject> goSteps;
    [SerializeField] private List<BMButton> btns;

    private int _step = 0;
    
    protected override void OnPreEnter(object param)
    {
        base.OnPreEnter(param);
        _step = 0;
        UpdateView();
    }

    public void OnClickDelete()
    {
        if (_step == 0 || _step == 1)
        {
            _step++;
            UpdateView();
        }
        else
        {
            PlayerPrefs.DeleteAll();
            Application.Quit();
        }
    }

    private void UpdateView()
    {
        for (int i = 0; i < goSteps.Count; i++)
        {
            goSteps[i].SetActive(i == _step);
        }

        foreach (var btn in btns)
        {
            btn.SetClickableState(true);
        }
    }
}
