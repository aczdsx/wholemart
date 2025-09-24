using RabbitDog;
using UnityEngine;
using WholeMart;

public class PropIconTest : MonoBehaviour
{
    [SerializeField] private ImageFromAtlas icon;
    [SerializeField] private PropType propType;

    public void LoadIconAsync()
    {
        icon.SetSprite(propType.GetThumbnailPath());
    }
}

