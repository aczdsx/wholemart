using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(SpriteRenderer))]
public class SimpleSpriteColorSwapper : SimpleSwapper
{
    [SerializeField] private SpriteRenderer image;
    [SerializeField] private SerializableDictionary<SimpleSwapType, Color> colors;
    [SerializeField] private SimpleSwapType currentType;
    public override SimpleSwapType CurrentType => currentType;
    
    private void Awake()
    {
        if (image == null)
            image = GetComponent<SpriteRenderer>();

        if (colors.TryGetValue(currentType, out var color))
            image.color = color;
    }

    public override void Swap(SimpleSwapType swapType)
    {
        if (currentType == swapType)
            return;

        if (!colors.ContainsKey(swapType))
            return;

        currentType = swapType;
        image.color = colors[swapType];
    }
}
