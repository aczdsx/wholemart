using RabbitDog;

namespace WholeMart
{
    public partial class SpecDataManager : SingletonMonoBehaviour<SpecDataManager>
    {
        public TOption GetOption(string key)
        {
            return TOption.Get(key);
        }
    }
}
