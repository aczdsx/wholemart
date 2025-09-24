using RabbitDog;
using UnityEngine;

public class MainBottomButton : CachedMonoBehaviour
{
    [SerializeField] private SimpleSwapper[] swappers;
    [SerializeField] private GameObject icon;
    
    private bool isLocked = false;
    
    public void SetLock(bool isLocked)
    {
        if (this.isLocked == isLocked)
            return;
        this.isLocked = isLocked;
        var type = isLocked ? SimpleSwapType.Disabled : SimpleSwapType.Normal;
        for (int i = 0; i < swappers.Length; i++)
        {
            swappers[i].Swap(type);
        }
    }
    
    public void SetActiveIcon(bool isActive)
    {
        icon.SetActive(isActive);
    }
}

