using System.Collections.Generic;
using RabbitDog;
using UnityEngine;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using UnityEngine.AddressableAssets;
using UnityEngine.Purchasing;
using WholeMart;
using WholeMart.UI;

[RegisterUILayer(UILayerType.Cover, UILayerAddressConstants.SplashMain)]
[RegisterScene("Splash", "Scenes/Splash.unity", typeof(SplashMain))]
public class SplashMain : UILayer
{
    [SerializeField] private AssetReferenceGameObject audioControllerRef;
    
    protected override void OnPreEnter(object param)
    {
        base.OnPreEnter(param);

        EnterAsync().Forget();
    }

    private async Awaitable EnterAsync()
    {
        await Awaitable.NextFrameAsync();
        await SceneTransition.FadeOutAsync();

        var handle = audioControllerRef.InstantiateAsync();
        var audioController = await handle.WaitUntilDone();
        audioController.name = "AudioController";
        DontDestroyOnLoad(audioController);
        SpecDataManager.Instance.LoadFromResource();
        UserDataManager.Instance.Initialize();
        LocalizationManager.Instance.Initialize("DefaultSet");
        TimerManager.Instance.Initialize(new TimerDataSourceImpl());
        
        var items = new List<ProductCatalogItem>();
        for (var i = 0; i < SpecDataManager.Instance.SpecShop.All.Count; i++)
        {
            var specShop = SpecDataManager.Instance.SpecShop.All[i];
            if (string.IsNullOrEmpty(specShop.product_id))
            {
                continue;
            }

            items.Add(new ProductCatalogItem
            {
                id = specShop.product_id,
                type = ProductType.Consumable,
            });
        }
        await CookAppsIapWrapper.Instance.Initialize(items, null);

        await AtlasManager.Instance.Initialize("Data/AtlasManager.asset");
        await TopPanelSingleUseHelper.Instance.Initialize("Prefabs/UI/Common/TopPanelBar/TopPanelContainer.prefab");
        
#if __DEV && __SRD
        SRDebug.Init();
#endif
        SceneTransition.Create<SceneTransition_Image>(SceneTransition_Image.TitleImagePath);
        await SceneTransition.FadeInAsync();
        SceneLoading.GoToNextScene("Lobby");
    }

    protected override void OnBackButton(ref bool offPrevUI) { }
}

