using RabbitDog;
using UnityEngine;

namespace WholeMart.UI
{
    public class LobbyEnvironmentRoot : CachedMonoBehaviour
    {
        [SerializeField] private Camera cartCamera;
        [SerializeField] private Cart cart;
        [SerializeField] private SpriteRenderer bg;

        public Camera CartCamera => cartCamera;
        public Cart Cart => cart;
        public SpriteRenderer Background => bg;
    }
}
