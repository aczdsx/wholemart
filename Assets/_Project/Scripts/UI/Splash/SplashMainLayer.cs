using UnityEngine;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using UnityEngine.AddressableAssets;
using WholeMart;

[RegisterUILayer(UILayerType.Cover, "Prefabs/UI/Splash/SplashMainLayer.prefab")]
[RegisterScene("Splash", "Scenes/Splash.unity", typeof(SplashMainLayer))]
public class SplashMainLayer : UILayer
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
        
        SceneTransition.Create<SceneTransition_FadeInOut>();
        await SceneTransition.FadeInAsync();
        SceneLoading.GoToNextScene("Lobby");
    }
}

