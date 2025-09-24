using UnityEngine;

namespace RabbitDog.UIManagements
{
    public interface ISceneTransition
    {
        Awaitable FadeInAsync();
        Awaitable FadeOutAsync();
    }
}
