using UnityEngine;
using UnityEngine.Events;

public class AnimationEventHandler : MonoBehaviour
{
    [SerializeField] private UnityEvent<string> OnEvent;

    public void PlaySFX(string sfx)
    {
        SoundManager.PlaySFX(sfx);
    }

    public void Event(string key)
    {
        OnEvent?.Invoke(key);
    }
}
