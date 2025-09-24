using CookApps.BM.Utility;
using RabbitDog.Utility;
using TMPro;
using UnityEditor.Localization;
using UnityEngine;
using UnityEngine.Localization.Settings;

[RequireComponent(typeof(TMP_Text))]
public class SimpleTextLocalKeySwapper : SimpleSwapper
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private SerializableDictionary<SimpleSwapType, string> keys;
    [SerializeField] private SimpleSwapType currentType;

    private async void Awake()
    {
        if (text == null)
            text = GetComponent<TMP_Text>();
        text.text = LocalizationManager.Instance.GetString(keys[currentType]);
    }

    public override void Swap(SimpleSwapType swapType)
    {
        if (currentType == swapType)
            return;

        if (!keys.ContainsKey(swapType))
            return;

        currentType = swapType;
        text.text = LocalizationManager.Instance.GetString(keys[currentType]);
    }
}
