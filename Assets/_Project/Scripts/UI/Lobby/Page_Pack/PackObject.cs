using System.Collections.Generic;
using Coffee.UIEffects;
using UnityEngine;
using UnityEngine.UI;

public class PackObject : MonoBehaviour
{
    [SerializeField] private List<Image> images;
    [SerializeField] private List<UIEffect> uiEffects;
    [SerializeField] private Color normalColor;
    [SerializeField] private Color dimmedColor;

    public void SetNormal()
    {
        foreach (var img in images)
        {
            img.color = normalColor;
        }

        foreach (var effect in uiEffects)
        {
            effect.enabled = false;
        }
    }

    public void SetDimmed()
    {
        foreach (var img in images)
        {
            img.color = dimmedColor;
        }

        foreach (var effect in uiEffects)
        {
            effect.enabled = true;
        }
    }


}
