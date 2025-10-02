using System.Collections;
using System.Collections.Generic;
using CookApps.Inspector;
using RabbitDog.Utility;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas))]
public class UIBezierLauncher : MonoBehaviour
{
    [Header("Movers to Launch (Assign your UIBezierMover components)")]
    public List<UIBezierMover> movers = new List<UIBezierMover>();

    [Header("Launch Settings")]
    [SerializeField, ReadOnly] private KeyCode repeatKey = KeyCode.K;
    public float interval = 0.2f;

    void Awake()
    {
        // 2) Raycaster�� �ʿ��ϴٸ� �ѵμ���
        if (GetComponent<GraphicRaycaster>() == null)
            gameObject.AddComponent<GraphicRaycaster>();

        // 3) ��� mover�� �� Canvas�� �ڽ����� �ű��
        foreach (var m in movers)
        {
            if (m != null)
                m.GetComponent<RectTransform>().SetParent(transform, false);
        }
    }

#if UNITY_EDITOR
    private void Update()
    {
        if (UnityEngine.InputSystem.Keyboard.current == null)
            return;
                
        if (UnityEngine.InputSystem.Keyboard.current.kKey.wasPressedThisFrame)
            Launch().Forget();
    }
#endif

    private async Awaitable Launch()
    {
        foreach (var mover in movers)
        {
            mover.StartMovement();
            await Awaitable.WaitForSecondsAsync(interval);
        }
    }
}
