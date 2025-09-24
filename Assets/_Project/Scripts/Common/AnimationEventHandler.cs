using System;
using UnityEngine;

public class AnimationEventHandler : MonoBehaviour
{
    #region field - serialized

    #endregion


    #region field - normal

    public event Action<string> OnEvent;

    #endregion


    #region public

    public void PlaySFX(string sfx)
    {
        SoundManager.PlaySFX(sfx);
    }

    public void Event(string key)
    {
        OnEvent?.Invoke(key);
    }

    #endregion

    #region protected

    #endregion

    #region private

    #endregion

    #region lifecycle

    #endregion
}