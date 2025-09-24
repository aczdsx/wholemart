
using JetBrains.Annotations;

namespace RabbitDog.UIManagements
{
    public abstract class SceneLoadingView : CachedMonoBehaviour
    {
        public abstract void SetViewOption([CanBeNull] object viewOption);
    }
}
