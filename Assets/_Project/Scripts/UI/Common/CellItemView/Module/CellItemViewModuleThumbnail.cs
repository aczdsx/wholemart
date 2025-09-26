using RabbitDog;
using RabbitDog.Utility;
using UnityEngine;
using UnityEngine.UI;

public class CellItemViewModuleThumbnail : CellItemViewModuleBase
{
    [SerializeField] private ImageFromAtlas imgThumbnail;

    public override void Init(RewardData data)
    {
        base.Init(data);

        imgThumbnail.gameObject.SetActive(true);
        imgThumbnail.SetSprite(data.Reward.SpriteName).Forget();
    }
}
