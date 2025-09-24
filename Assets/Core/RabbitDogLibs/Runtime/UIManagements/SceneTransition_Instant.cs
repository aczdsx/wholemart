using UnityEngine;

namespace RabbitDog.UIManagements
{
    public class SceneTransition_Instant : ISceneTransition
    {
        public static SceneTransition_Instant Default { get; } = new SceneTransition_Instant();
        
        public async Awaitable FadeInAsync()
        {
            await Awaitable.NextFrameAsync();
        }

        public async Awaitable FadeOutAsync()
        {
            await Awaitable.NextFrameAsync();
        }
    }
}
