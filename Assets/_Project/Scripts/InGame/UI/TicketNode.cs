using System;
using Coffee.UIExtensions;
using Cysharp.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WholeMart;

public class TicketNode : MonoBehaviour
{
    [Serializable]
    public class IconDict : SerializableDictionary<PropType, Sprite> { }

    [SerializeField] private IconDict ticketIcons;
    [SerializeField] private Image ticketIcon;
    [SerializeField] private TMP_Text ticketCountText;
    [SerializeField] private UIParticle uiparticle;

    public Transform Target => ticketIcon.transform;

    private void Awake()
    {
        SetCount(0);
    }

    public void SetTicketIcon(PropType propType)
    {
        if (ticketIcons.TryGetValue(propType, out var icon))
        {
            ticketIcon.sprite = icon;
        }
    }

    public void SetCount(int count)
    {
        gameObject.SetActive(count > 0);
        ticketCountText.SetText(count);
        uiparticle.Play();
    }
}

