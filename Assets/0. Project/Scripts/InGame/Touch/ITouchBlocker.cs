
namespace WholeMart.InGame.Touch
{
    /// <summary>
    /// touch manager에서 터치 리스너들을 선별하는 인터페이스
    /// </summary>
    public interface ITouchBlocker
    {
        bool IsAllowListener(string listenerName);
        void OnClicked(string buttonName);
    }
}
