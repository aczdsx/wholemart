using RabbitDog;

namespace WholeMart.UI
{
    public abstract class LobbyPageBase : CachedMonoBehaviour
    {
        public LobbyMainLayer lobbyMain { get; set; }

        /// <summary>
        /// 스크린에 조금이라도 보이게 되었을 때
        /// </summary>
        public virtual void OnEnter()
        {
        }

        /// <summary>
        /// 스크린에서 완전히 안보이게 되었을 때
        /// </summary>
        public virtual void OnExit()
        {
        }

        /// <summary>
        /// 스크린 중앙에 도착하였을 때
        /// </summary>
        public virtual void OnGoTo()
        {
        }
    }
}