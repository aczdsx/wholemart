using UnityEngine;

namespace WholeMart.Common
{
    public class Env : MonoBehaviour
    {
        public static Env Current { get; private set; }
        [SerializeField] private Camera mainCamera;
        [SerializeField] private Light mainLight;

        public Camera MainCamera => mainCamera;
        public Light MainLight => mainLight;

        public void Activate()
        {
            gameObject.SetActive(true);
            Current = this;
        }

        public void Deactivate()
        {
            gameObject.SetActive(false);
            if (Current == this)
            {
                Current = null;
            }
        }
    }
}
