using System;
using UnityEngine;
using UnityEngine.UI;

namespace WholeMart.UI
{
    public class LobbyPreview : MonoBehaviour
    {
        [SerializeField] private RawImage raw;
        
        private Camera cam;
        RenderTexture rt;

        public void SetCamera(Camera camera)
        {
            cam = camera;
            if (rt != null)
            {
                cam.targetTexture = rt;
            }
        }
        
        void Start()
        {
            var h = 2048;//1024;
            var w = Mathf.RoundToInt((float)Screen.width * h / Screen.height);
            rt = new RenderTexture(w, h, 16, RenderTextureFormat.ARGB32) { useMipMap = true, antiAliasing = 4, filterMode = FilterMode.Bilinear };
            rt.Create();
            raw.texture = rt;
            raw.enabled = true;
        }

        private void OnDestroy()
        {
            if (cam != null)
            {
                cam.targetTexture = null;
            }
            if (rt != null)
            {
                rt.Release();
                Destroy(rt);
                rt = null;
            }
        }
    }
}
