using UnityEngine;
using UnityEngine.UI;

namespace WholeMart.UI
{
    public class LobbyPreview : MonoBehaviour
    {
        [SerializeField] private Camera cam;
        [SerializeField] private RawImage raw;
        RenderTexture rt;

        void Start()
        {
            var h = 2048;//1024;
            var w = Mathf.RoundToInt((float)Screen.width * h / Screen.height);
            rt = new RenderTexture(w, h, 16, RenderTextureFormat.ARGB32) { useMipMap = true, antiAliasing = 4, filterMode = FilterMode.Bilinear };
            rt.Create();
            raw.texture = rt;
            raw.enabled = true;
            cam.targetTexture = rt;
        }
    }
}
