using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas))]
public class UIBezierLauncher : MonoBehaviour
{
    [Header("Movers to Launch (Assign your UIBezierMover components)")]
    public List<UIBezierMover> movers = new List<UIBezierMover>();

    [Header("Launch Settings")]
    public KeyCode launchKey = KeyCode.L;
    public float interval = 0.2f;

    // 이 런처가 붙은 GameObject 위에 자동으로 붙을 Canvas
    private Canvas moverCanvas;

    void Awake()
    {
        // 1) 자신(GameObject)에 Canvas를 붙여두고 별도 Canvas로 사용
        moverCanvas = GetComponent<Canvas>();
        moverCanvas.overrideSorting = true;
        moverCanvas.sortingOrder = 100;    // 메인보다 위에 보이게

        // 2) Raycaster는 필요하다면 켜두세요
        if (GetComponent<GraphicRaycaster>() == null)
            gameObject.AddComponent<GraphicRaycaster>();

        // 3) 모든 mover를 이 Canvas의 자식으로 옮기기
        foreach (var m in movers)
        {
            if (m != null)
                m.GetComponent<RectTransform>().SetParent(transform, false);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(launchKey))
            StartCoroutine(LaunchRoutine());
    }

    IEnumerator LaunchRoutine()
    {
        foreach (var mover in movers)
        {
            if (mover != null)
                mover.StartMovement();
            yield return new WaitForSeconds(interval);
        }
    }
}
