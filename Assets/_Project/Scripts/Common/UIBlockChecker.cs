using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class UIBlockChecker : MonoBehaviour
{
    public void CheckUIBlock(Vector2 screenPosition)
    {
        PointerEventData pointerData = new PointerEventData(EventSystem.current);
        pointerData.position = screenPosition;

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);

        Debug.Log("---- UI Elements Blocking Touch ----");
        foreach (RaycastResult result in results)
        {
            Debug.Log(result.gameObject.name);
        }
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            CheckUIBlock(Input.mousePosition);
        }
    }
}
