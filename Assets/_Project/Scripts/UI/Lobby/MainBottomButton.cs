using PrimeTween;
using RabbitDog;
using UnityEngine;
using UnityEngine.UI;

public class MainBottomButton : CachedMonoBehaviour
{
    [SerializeField] private SimpleSwapper[] swappers;
    [SerializeField] private Transform icon;
    [SerializeField] private LayoutElement layoutElement;
    
    private bool isInit = false;
    private bool isSelected = false;
    private Sequence seq; 
    
    public void SetSelected(bool isSelected)
    {
        if (isInit && this.isSelected == isSelected)
                return;
        isInit = true;
        this.isSelected = isSelected;
        swappers.Swap(isSelected ? SimpleSwapType.Normal : SimpleSwapType.Disabled);
        var targetScale = 1f;
        var prevScale = 1.2f;
        if (isSelected)
        {
            targetScale = 1.2f;
            prevScale = 1f;
        }

        if (seq.isAlive)
        {
            seq.Stop();
        }

        seq = Sequence.Create();
        seq.Chain(Tween.Scale(icon, targetScale, 0.1f, Ease.OutCirc));
        seq.Insert(0, Tween.Custom(layoutElement, prevScale, targetScale, 0.1f, (target, value) => target.flexibleWidth = value, Ease.OutCirc));
    }
}

