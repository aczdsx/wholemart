using UnityEngine;

public class CellItemViewModuleBase : MonoBehaviour
{
    private RewardData data;

    public virtual void Init(RewardData data)
    {
        this.data = data;
    }
}
