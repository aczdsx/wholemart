using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class SimpleTextLocalKeySwapper : SimpleSwapper
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private SerializableDictionary<SimpleSwapType, string> keys;
    [SerializeField] private SimpleSwapType currentType;
    public override SimpleSwapType CurrentType => currentType;
    
    private async void Awake()
    {
        if (text == null)
            text = GetComponent<TMP_Text>();
        
        if (keys.TryGetValue(currentType, out var key))
            text.text = LocalizationManager.Instance.GetString(key);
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
