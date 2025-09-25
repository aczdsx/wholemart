using RabbitDog.UIManagements;

namespace WholeMart.UI
{
    [RegisterUILayer(UILayerType.Cover, "Prefabs/UI/Loading/LoadingMain.prefab")]
    [RegisterScene("SceneLoading", "Scenes/Loading.unity", typeof(LoadingMain))]
    public class LoadingMain : SceneLoading
    {
        
    }
}
