using System;
using UnityEngine;

public enum eTutorialPointerDirection
{
    UP,
    UPRIGHT,
    UPLEFT,
    DOWN,
    DOWNRIGHT,
    DOWNLEFT,
    LEFT,
    RIGHT
}

public class TutorialPointer : MonoBehaviour
{
    [Serializable]
    public struct PointerInfo
    {
        public Vector3 rotation;
        public Vector3 scale;
    }
    [SerializeField] private eTutorialPointerDirection direction = eTutorialPointerDirection.UP;
    [SerializeField] private Transform pointer = null;
    [SerializeField] private Animator anim = null;
    [SerializeField] private SerializableDictionary<eTutorialPointerDirection, PointerInfo> pointerInfoDict = new ();
    [SerializeField] private string animTrigger = string.Empty;

    public void Activate(eTutorialPointerDirection direction)
    {
        this.direction = direction;
        Activate();
    }

    public void Activate()
    {
        if (Application.isPlaying)
            SoundManager.PlaySFX("sfx_show_tutorial");

        pointer.gameObject.SetActive(true);

        var info = pointerInfoDict[direction];
        pointer.localRotation = Quaternion.Euler(info.rotation);
        pointer.localScale = info.scale;
        if (!string.IsNullOrEmpty(animTrigger) && anim != null)
        {
            anim.GetComponent<Animator>().SetTrigger(animTrigger);
        }
    }

    public void DeActivate()
    {
        pointer.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        DeActivate();
    }

    private void OnDisable()
    {
        DeActivate();
    }
}
