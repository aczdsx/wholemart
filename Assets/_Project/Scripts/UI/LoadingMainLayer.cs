using RabbitDog.UIManagements;

namespace WholeMart.UI
{
    [RegisterUILayer(UILayerType.Cover, "Prefabs/UI/Loading/LoadingMainLayer.prefab")]
    [RegisterScene("SceneLoading", "Scenes/Loading.unity", typeof(LoadingMainLayer))]
    public class LoadingMainLayer : SceneLoading
    {
        
    }
}
