using CookApps.Iap.Result;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using RabbitDog;
using RabbitDog.Utility;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using WholeMart;

public class ShopProductNode : CachedMonoBehaviour
{
    private AsyncOperationHandle<GameObject> loadedHandle;
    private SpecShop spec;

    protected override void OnDestroy()
    {
        base.OnDestroy();
        if (loadedHandle.IsValid())
        {
            loadedHandle.Release();
        }
    }

    public void UpdateUI(SpecShop spec)
    {
        this.spec = spec;
        LoadShopPrefab(spec).Forget();
    }

    private async Awaitable LoadShopPrefab(SpecShop spec)
    {
        if (loadedHandle.IsValid())
        {
            loadedHandle.Release();
        }
        
        var handle = Addressables.InstantiateAsync($"Prefabs/UI/Pool/Shop/Shop_PackageSlot_{spec.id}.prefab", CachedTr);
        loadedHandle = handle;
        await handle.WaitUntilDone();

        if (!handle.IsValid())
            return;

        var product = handle.Result.GetComponent<ShopProduct>();
        product.UpdateUI(spec);
    }
}
