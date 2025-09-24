using RabbitDog.UIManagements;

[RegisterUILayer(UILayerType.Cover, "Prefabs/UI/Splash/SplashMainLayer.prefab")]
[RegisterScene("Splash", "Scenes/Splash.unity", typeof(SplashMainLayer))]
public class SplashMainLayer : UILayer
{
    protected override void OnPreEnter(object param)
    {
        base.OnPreEnter(param);
        SceneTransition.FadeOutAsync();
    }
}

