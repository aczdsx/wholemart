using System.Collections.Generic;
using CookApps.AnalyticsLite;
using CookApps.BadWordFilter;
using RabbitDog;
using UnityEngine;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using UnityEngine.AddressableAssets;
using UnityEngine.Purchasing;
using UnityEngine.ResourceManagement.AsyncOperations;
using WholeMart;
using WholeMart.InGame;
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
 
        var audioControllerLoadingHandle = audioControllerRef.InstantiateAsync();
        TimerManager.Instance.Initialize(new TimerDataSourceImpl());
        SpecDataManager.Instance.LoadFromResource();
        UserDataManager.Instance.Initialize();

        LocalNotificationManager.Initialize();
        LocalNotificationManager.RequestPermission();
        // 앱이벤트 UID 세팅
        CAppEventLite.UID = (long)SystemInfo.deviceUniqueIdentifier.djb2Hash();

        // 파이어베이스 UID 세팅
        LogManager.SetFirebaseSetUserID(SystemInfo.deviceUniqueIdentifier);

        // 앱이벤트
        LogManager.progress(0);
        LogManager.LOGIN();

        var handles = new List<Awaitable>();
        handles.Add(LocalizationManager.Instance.Initialize("Localization"));
        handles.Add(AlertMessageManager.Instance.Initialize());
        
        //AppsFlyer 초기화
        AppsflyerManager.Instance.AppsflyerInit();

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
        var iapTask = CookAppsIapWrapper.Instance.Initialize(items, null);

        handles.Add(AtlasManager.Instance.Initialize("Data/AtlasManager.asset"));
        
        UserDataManager.Instance.GetBasicData().CheckSendRetentionEvent();
#if __DEV && __SRD
        SRDebug.Init();
#endif
        var stageData = UserDataManager.Instance.GetStageData();
        SceneTransition.Create<SceneTransition_Image>(SceneTransition_Image.TitleImagePath);
        handles.Add(SceneTransition.FadeInAsync());

        for (var i = 0; i < handles.Count; i++)
        {
            await handles[i];
        }
        await TopPanelSingleUseHelper.Instance.Initialize("Prefabs/UI/Common/TopPanelBar/TopPanelContainer.prefab");
        await iapTask;
        var audioController = await audioControllerLoadingHandle.WaitUntilDone();
        audioController.name = "AudioController";
        DontDestroyOnLoad(audioController);
        SettingOptions.Initialize();

        if (stageData.NextStage < 3)
        {
            InGameSession.MakeInGameEnterInfo(null, out var inGameEnterInfo);
            InGameSession.StartScene(inGameEnterInfo);
        }
        else
        {
            SceneUILayerManager.Instance.ChangeScene("Lobby");
        }
    }

    protected override void OnBackButton(ref bool offPrevUI) { }
}

