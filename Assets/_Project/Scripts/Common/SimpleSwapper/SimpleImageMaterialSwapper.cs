using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class SimpleImageMaterialSwapper : SimpleSwapper
{
    [SerializeField] private Image image;
    [SerializeField] private SerializableDictionary<SimpleSwapType, Material> materials;
    [SerializeField] private SimpleSwapType currentType;
    public override SimpleSwapType CurrentType => currentType;
    
    private void Awake()
    {
        if (image == null)
            image = GetComponent<Image>();

        if (materials.TryGetValue(currentType, out var material))
            image.material = material;
    }

    public override void Swap(SimpleSwapType swapType)
    {
        if (currentType == swapType)
            return;

        currentType = swapType;
        materials.TryGetValue(currentType, out var material);
        image.material = material;
    }
}
