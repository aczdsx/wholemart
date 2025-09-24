// TouchSnifferInspector_NewInput.cs
// Inspector-only touch debugger for the NEW Input System only.
// - Uses UnityEngine.InputSystem.EnhancedTouch (no legacy Input.* APIs)
// - No Console logs or on-screen overlay; values appear only in the Inspector
// - Requires: Project Settings → Player → Active Input Handling = Input System (New)
// - Ensure EventSystem has InputSystemUIInputModule for proper UI raycasts

using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

namespace WholeMart.Common
{

    [DefaultExecutionOrder(-10000)]
    public class TouchSniffer : MonoBehaviour
    {
#if UNITY_EDITOR
        [Header("Setup")]
        [Tooltip("If null, will use Camera.main")] public Camera targetCamera;

        [Header("Last Pointer")]
        [SerializeField] Vector2 lastScreenPos;
        [SerializeField] int lastFingerIndex;

        [Header("EventSystem State")]
        [SerializeField] GameObject currentSelected;
        [SerializeField] bool isPointerOverUI; // derived from RaycastAll results

        [Header("Top UI Hit")]
        [SerializeField] GameObject topUiObject;

        [Header("UI Raycast Stack (front -> back)")]
        [SerializeField, TextArea(3, 20)] string uiStackText;

        [Header("Likely UI Handlers (topmost hierarchy)")]
        [SerializeField, TextArea(3, 12)] string likelyHandlersText;

        [Header("World 3D Hits (near -> far)")]
        [SerializeField, TextArea(2, 12)] string world3DText;

        [Header("World 2D Hits (near -> far)")]
        [SerializeField, TextArea(2, 12)] string world2DText;

        void Awake()
        {
            if (targetCamera == null) targetCamera = Camera.main;
        }

        void OnEnable()
        {
            // NEW input system: enable enhanced touch + mouse → touch simulation in editor
            EnhancedTouchSupport.Enable();
#if UNITY_EDITOR
            TouchSimulation.Enable();
#endif
            Touch.onFingerDown += OnFingerDown;
        }

        void OnDisable()
        {
            Touch.onFingerDown -= OnFingerDown;
#if UNITY_EDITOR
            TouchSimulation.Disable();
#endif
            EnhancedTouchSupport.Disable();
        }

        void Update()
        {
            // keep selection state fresh for inspector
            var es = EventSystem.current;
            currentSelected = es ? es.currentSelectedGameObject : null;
        }

        void OnFingerDown(Finger finger)
        {
            var pos = finger.screenPosition;
            lastScreenPos = pos;
            lastFingerIndex = finger.index; // 0-based index of active finger

            // Build UI raycast
            var es = EventSystem.current;
            var uiResults = new List<RaycastResult>();
            if (es != null)
            {
                var ped = new PointerEventData(es) { position = pos };
                es.RaycastAll(ped, uiResults);
            }
            isPointerOverUI = uiResults.Count > 0; // robust for new input system
            topUiObject = uiResults.Count > 0 ? uiResults[0].gameObject : null;
            uiStackText = BuildUiStack(uiResults);
            likelyHandlersText = BuildLikelyHandlers(topUiObject);

            // World raycasts
            var cam = targetCamera ? targetCamera : Camera.main;
            var ray = cam ? cam.ScreenPointToRay(pos) : new Ray(Vector3.zero, Vector3.forward);
            world3DText = BuildWorld3D(ray);
            world2DText = BuildWorld2D(ray);

    #if UNITY_EDITOR
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
    #endif
        }

        string BuildUiStack(List<RaycastResult> results)
        {
            if (results == null || results.Count == 0) return "(none)";
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < results.Count; i++)
            {
                var r = results[i];
                sb.AppendLine($"{i}. {r.gameObject.name}  [module:{r.module}, dist:{r.distance:0.###}]");
            }
            return sb.ToString();
        }

        string BuildLikelyHandlers(GameObject go)
        {
            if (!go) return "(none)";
            var sb = new System.Text.StringBuilder();
            int cap = 6;
            foreach (var t in GetHierarchyUpwards(go.transform).Take(cap))
            {
                var comps = t.GetComponents<MonoBehaviour>();
                if (comps == null || comps.Length == 0) continue;
                var handlers = new List<string>();
                foreach (var c in comps)
                {
                    if (!c) continue; // missing script
                    if (c is IPointerClickHandler) handlers.Add("IPointerClickHandler");
                    if (c is IPointerDownHandler) handlers.Add("IPointerDownHandler");
                    if (c is IPointerUpHandler) handlers.Add("IPointerUpHandler");
                    if (c is IBeginDragHandler) handlers.Add("IBeginDragHandler");
                    if (c is IDragHandler) handlers.Add("IDragHandler");
                    if (c is IEndDragHandler) handlers.Add("IEndDragHandler");
                    if (c is ISelectHandler) handlers.Add("ISelectHandler");
                    if (c is ISubmitHandler) handlers.Add("ISubmitHandler");
                    if (c is ICancelHandler) handlers.Add("ICancelHandler");
                }
                if (handlers.Count > 0)
                    sb.AppendLine($"• {t.name} -> {string.Join(", ", handlers.Distinct())}");
            }
            return sb.Length > 0 ? sb.ToString() : "(none)";
        }

        string BuildWorld3D(Ray ray)
        {
            var arr = Physics.RaycastAll(ray, Mathf.Infinity);
            if (arr == null || arr.Length == 0) return "(none)";
            var ordered = arr.OrderBy(h => h.distance);
            var sb = new System.Text.StringBuilder();
            int i = 0;
            foreach (var h in ordered)
                sb.AppendLine($"{i++}. {h.collider.name}  dist:{h.distance:0.###}  layer:{LayerMask.LayerToName(h.collider.gameObject.layer)}");
            return sb.ToString();
        }

        string BuildWorld2D(Ray ray)
        {
            var arr = Physics2D.GetRayIntersectionAll(ray, Mathf.Infinity);
            if (arr == null || arr.Length == 0) return "(none)";
            var ordered = arr.OrderBy(h => h.distance);
            var sb = new System.Text.StringBuilder();
            int i = 0;
            foreach (var h in ordered)
                sb.AppendLine($"{i++}. {h.collider.name}  dist:{h.distance:0.###}  layer:{LayerMask.LayerToName(h.collider.gameObject.layer)}");
            return sb.ToString();
        }

        System.Collections.Generic.IEnumerable<Transform> GetHierarchyUpwards(Transform from)
        {
            for (var cur = from; cur != null; cur = cur.parent) yield return cur;
        }

        [ContextMenu("Clear Last Capture")]
        void ClearCapture()
        {
            lastScreenPos = default;
            lastFingerIndex = 0;
            currentSelected = null;
            isPointerOverUI = false;
            topUiObject = null;
            uiStackText = likelyHandlersText = world3DText = world2DText = string.Empty;
#if UNITY_EDITOR
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
#endif
        }
#endif
    }
}
