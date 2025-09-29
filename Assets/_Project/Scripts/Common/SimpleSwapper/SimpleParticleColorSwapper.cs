using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(ParticleSystem))]
public class SimpleParticleColorSwapper : SimpleSwapper
{
    [SerializeField] private new ParticleSystem particleSystem;
    [SerializeField] private SerializableDictionary<SimpleSwapType, Color> colors;
    [SerializeField] private SimpleSwapType currentType;
    public override SimpleSwapType CurrentType => currentType;
    
    private void Awake()
    {
        if (particleSystem == null)
            particleSystem = GetComponent<ParticleSystem>();

        var main = particleSystem.main;
        
        if (colors.TryGetValue(currentType, out var color))
            main.startColor = color;
    }

    public override void Swap(SimpleSwapType swapType)
    {
        if (currentType == swapType)
            return;

        if (!colors.ContainsKey(swapType))
            return;

        currentType = swapType;
        var main = particleSystem.main;
        main.startColor = colors[swapType];
    }
}
