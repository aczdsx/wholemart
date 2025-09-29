
using UnityEngine;
using UnityEngine.UI;


[RequireComponent(typeof(Image))]
public class SimpleImageSwapper : SimpleSwapper
{
    [SerializeField] private Image image;
    [SerializeField] private SerializableDictionary<SimpleSwapType, Sprite> sprites;
    [SerializeField] private SimpleSwapType currentType;
    public override SimpleSwapType CurrentType => currentType;
    
    private void Awake()
    {
        if (image == null)
            image = GetComponent<Image>();

        if (sprites.TryGetValue(currentType, out var sprite))
            image.sprite = sprite;
    }

    public override void Swap(SimpleSwapType swapType)
    {
        if (currentType == swapType)
            return;

        if (!sprites.ContainsKey(swapType))
            return;

        currentType = swapType;
        if (image != null)
            image.sprite = sprites[swapType];
    }
}
