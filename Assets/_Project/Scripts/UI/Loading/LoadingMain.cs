using RabbitDog.UIManagements;

namespace WholeMart.UI
{
    [RegisterUILayer(UILayerType.Cover, UILayerAddressConstants.LoadingMain)]
    [RegisterScene("SceneLoading", "Scenes/Loading.unity", typeof(LoadingMain))]
    public class LoadingMain : SceneLoading
    {
        
    }
}
