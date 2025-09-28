#if UNITY_EDITOR
using System;
using RabbitDog;
using RabbitDog.Utility;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;
using WholeMart;

public class PropIconTest : MonoBehaviour
{
    [SerializeField] private Image icon;

    public async Awaitable SetThumbnailAsync(PropType propType)
    {
        icon.enabled = false;
        var handle = Addressables.LoadAssetAsync<Sprite>(propType.GetThumbnailPath());
        await handle.WaitUntilDone();
        icon.sprite = handle.Result;
        icon.enabled = true;
    }

}
#endif
