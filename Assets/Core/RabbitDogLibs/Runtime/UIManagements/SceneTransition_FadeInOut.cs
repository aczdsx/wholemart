using RabbitDog.Utility;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;

namespace RabbitDog.UIManagements
{
    public class SceneTransition_FadeInOut : MonoBehaviour, ISceneTransition
    {
        [SerializeField] private Image dim;
        private float fadeInDuration = 0.25f;
        private float fadeOutDuration = 0.5f;

        public static async Awaitable<SceneTransition_FadeInOut> Create()
        {
            var go = new GameObject();
            var dimLayer = go.AddComponent<Image>();
            dimLayer.color = new Color(0f, 0f, 0f, 0f);
            var handle = Addressables.LoadAssetAsync<Texture2D>("Sprites/Common/black.png");
            var sprite = await handle.WaitUntilDone();
            dimLayer.sprite = Sprite.Create(sprite, new Rect(0, 0, 4, 4), Vector2.one * 0.5f);
            var dimLayerTr = go.GetComponent<RectTransform>();
            
            dimLayerTr.anchorMax = Vector2.one;
            dimLayerTr.anchorMin = Vector2.zero;
            dimLayerTr.sizeDelta = Vector2.zero;

            DontDestroyOnLoad(go);
            var comp = go.AddComponent<SceneTransition_FadeInOut>();
            comp.dim = dimLayer;
            return comp;
        }

        public async Awaitable FadeInAsync()
        {
            Color color = dim.color;
            float diff = 1f - color.a;
            while (color.a < 1f)
            {
                color.a += diff * Time.deltaTime / fadeInDuration;
                dim.color = color;
                await Awaitable.NextFrameAsync();
            }
        }

        public async Awaitable FadeOutAsync()
        {
            Color color = dim.color;
            float diff = 0f - color.a;
            while (color.a > 0f)
            {
                color.a += diff * Time.deltaTime / fadeOutDuration;
                dim.color = color;
                await Awaitable.NextFrameAsync();
            }

            Destroy(dim.sprite);
            Destroy(gameObject);
        }
    }
}
