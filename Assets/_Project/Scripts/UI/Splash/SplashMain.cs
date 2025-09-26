using UnityEngine;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using UnityEngine.AddressableAssets;
using WholeMart;
using WholeMart.UI;

[RegisterUILayer(UILayerType.Cover, "Prefabs/UI/Splash/SplashMain.prefab")]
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
        TimerManager.Instance.Initialize(new TimerDataSourceImpl());
        await TopPanelSingleUseHelper.Instance.Initialize("Prefabs/UI/Common/TopPanelBar/TopPanelContainer.prefab");
        
        SceneTransition.Create<SceneTransition_Image>(SceneTransition_Image.TitleImagePath);
        await SceneTransition.FadeInAsync();
        SceneLoading.GoToNextScene("Lobby");
    }

    protected override void OnBackButton(ref bool offPrevUI) { }
}

