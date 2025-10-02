using System.Collections.Generic;
using RabbitDog.UIManagements;
using UnityEngine;
using WholeMart;
using WholeMart.Common;

[RegisterUILayer(UILayerType.Popup, UILayerAddressConstants.PopupDeleteAccount)]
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
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;    
#else
            Application.Quit();
#endif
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
