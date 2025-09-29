
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class SimpleTextMaterialSwapper : SimpleSwapper
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private SerializableDictionary<SimpleSwapType, Material> materials;
    [SerializeField] private SimpleSwapType currentType;
    public override SimpleSwapType CurrentType => currentType;
    
    private void Awake()
    {
        if (text == null)
            text = GetComponent<TMP_Text>();

        if (materials.TryGetValue(currentType, out var material))
            text.fontMaterial = material;
    }

    public override void Swap(SimpleSwapType swapType)
    {
        if (currentType == swapType)
            return;

        if (!materials.ContainsKey(swapType))
            return;

        currentType = swapType;
        text.fontMaterial = materials[swapType];
    }
}
