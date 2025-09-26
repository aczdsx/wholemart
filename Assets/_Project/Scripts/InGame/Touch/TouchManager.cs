using System.Collections.Generic;
using RabbitDog;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Pool;
using UnityEngine.InputSystem.EnhancedTouch;

namespace WholeMart.InGame.Touch
{
    public class TouchManager : CachedMonoBehaviour
    {
        private static TouchManager instance;
        public static TouchManager Instance => instance;
        private static bool IsAlive() => !ReferenceEquals(instance, null);
        
        private readonly List<ITouchBlocker> _blockers = new();
        private List<ITouchListener> managedListeners = new ();
        private List<ITouchListener> willAddListeners = new ();
        private List<ITouchListener> willRemoveListeners = new ();

        private int layerMask;

        [SerializeField] private TouchCorrectionCylinder cylinderPrefab;
        [SerializeField] private Camera rayCamera;

        // Multitouch state per finger
        private class TouchState
        {
            public int TouchId;
            public Vector2 StartPos;
            public Vector2 Pos;
            public Vector2 Delta;
            public ITouchListener Listener;
            public TouchCorrectionCylinder Cylinder;
        }

        private readonly Dictionary<int, TouchState> activeTouches = new ();
        private RaycastHit[] hits = new RaycastHit[8];
        private ObjectPool<TouchCorrectionCylinder> cylinderPool;
        public bool IsTouching => activeTouches.Count > 0;

        protected void Awake()
        {
            instance = this;
            SetDefaultLayerMask();

            EnhancedTouchSupport.Enable();

            // Initialize cylinder pool
            cylinderPool = new ObjectPool<TouchCorrectionCylinder>(
                createFunc: () =>
                {
                    var inst = Instantiate(cylinderPrefab, transform);
                    inst.gameObject.SetActive(false);
                    return inst;
                },
                actionOnGet: c =>
                {
                    c.Clear();
                    c.gameObject.SetActive(true);
                },
                actionOnRelease: c =>
                {
                    c.Clear();
                    c.gameObject.SetActive(false);
                },
                actionOnDestroy: c =>
                {
                    if (c != null)
                        Destroy(c.gameObject);
                },
                collectionCheck: false,
                defaultCapacity: 4,
                maxSize: 16
            );
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            
            // clear all listeners
            _blockers.Clear();
            managedListeners.Clear();
            willAddListeners.Clear();
            willRemoveListeners.Clear();
            
            CancelAllTouches();

            EnhancedTouchSupport.Disable();
            instance = null;
            cylinderPool.Dispose();
            cylinderPool = null;
        }

        public void SetLayerMask(Camera rayCamera, params int[] masks)
        {
            layerMask = 0;
            for (var i = 0; i < masks.Length; i++)
            {
                layerMask |= 1 << masks[i];
            }
            this.rayCamera = rayCamera;
        }

        public void SetDefaultLayerMask()
        {
            layerMask = 1 << LayerMask.NameToLayer("Prop");
            layerMask |= 1 << LayerMask.NameToLayer("InGameBoosterNode");
            layerMask |= 1 << LayerMask.NameToLayer("Ground");
            layerMask |= 1 << LayerMask.NameToLayer("TutorialObject");
            rayCamera = InGameManager.MainCamera;
        }

        public static void AddTouchable(ITouchListener target)
        {
            if (!IsAlive())
                return;
            Instance.willAddListeners.Add(target);
        }

        public static void RemoveTouchable(ITouchListener target)
        {
            if (!IsAlive())
                return;
            Instance.willRemoveListeners.Add(target);
        }

        public static void AddBlocker(ITouchBlocker blocker)
        {
            if (!IsAlive())
                return;

            if (blocker == null)
                return;

            if (Instance._blockers.Contains(blocker))
                return;

            Instance._blockers.Add(blocker);
        }

        public static void RemoveBlocker(ITouchBlocker blocker)
        {
            if (!IsAlive())
                return;

            Instance._blockers.Remove(blocker);
        }

        public void CancelAllTouches()
        {
            if (activeTouches.Count == 0)
                return;

            foreach (var kv in activeTouches)
            {
                kv.Value.Listener?.TouchCanceled();
                cylinderPool.Release(kv.Value.Cylinder);
            }
            activeTouches.Clear();
        }

        private void SetCylinderPosition(TouchCorrectionCylinder cyl, Vector2 screenPos)
        {
            Ray ray = rayCamera.ScreenPointToRay(screenPos);
            cyl.CachedTr.position = ray.origin;
            cyl.CachedTr.rotation = Quaternion.LookRotation(ray.direction);
        }

        private void Update()
        {
            HandleTouchInput();
            ApplyModifiedTouchListeners();
        }

        private void HandleTouchInput()
        {
            var touches = UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches;

            for (int i = 0; i < touches.Count; i++)
            {
                var t = touches[i];
                switch (t.phase)
                {
                    case UnityEngine.InputSystem.TouchPhase.Began:
                        TouchBegan(t);
                        break;
                    case UnityEngine.InputSystem.TouchPhase.Moved:
                        TouchMoved(t);
                        break;
                    case UnityEngine.InputSystem.TouchPhase.Stationary:
                        // Ignore; treat as no-op for now
                        break;
                    case UnityEngine.InputSystem.TouchPhase.Ended:
                    case UnityEngine.InputSystem.TouchPhase.Canceled:
                        TouchEnded(t);
                        break;
                }
            }
        }

        private bool IsAllowedByAllBlockers(string listenerName)
        {
            foreach (var blocker in _blockers)
            {
                if (!blocker.IsAllowListener(listenerName))
                {
                    return false;
                }
            }
            return true;
        }

        private void TouchBegan(UnityEngine.InputSystem.EnhancedTouch.Touch touch)
        {
            Vector2 touchPos = touch.screenPosition;
            Vector2 deltaPos = Vector2.zero;
            Vector2 touchStartPos = touchPos;

            bool uiTouch = EventSystem.current != null && IsPointerOverUIObject(touchPos);
            if (uiTouch)
            {
                return;
            }

            // Always allocate cylinder and state for this touch
            var cyl = cylinderPool.Get();
            SetCylinderPosition(cyl, touchPos);
            var state = new TouchState
            {
                TouchId = touch.touchId,
                StartPos = touchStartPos,
                Pos = touchPos,
                Delta = deltaPos,
                Listener = null,
                Cylinder = cyl,
            };
            activeTouches[touch.touchId] = state;

            // Try to determine initial listener
            Ray ray = rayCamera.ScreenPointToRay(touchPos);
            if (!Physics.Raycast(ray, out RaycastHit hit, rayCamera.transform.position.y + 10f, layerMask))
            {
                return;
            }

            ITouchListener hitListener;
            if (hit.transform.gameObject.layer == LayerMask.NameToLayer("Ground"))
            {
                hitListener = cyl.GetMostNearestObject();
            }
            else
            {
                hitListener = hit.transform.GetComponentInParent<ITouchListener>();
            }

            if (hitListener != null && IsAllowedByAllBlockers(hitListener.ListenerName))
            {
                state.Listener = hitListener;
                hitListener.TouchBegan(touchPos);
            }
        }

        private void TouchMoved(UnityEngine.InputSystem.EnhancedTouch.Touch touch)
        {
            if (!activeTouches.TryGetValue(touch.touchId, out var state))
            {
                return;
            }

            Vector2 curPos = touch.screenPosition;
            Vector2 deltaPos = curPos - state.Pos;
            state.Delta = deltaPos;
            state.Pos = curPos;

            // Update cylinder position for this touch every frame
            SetCylinderPosition(state.Cylinder, state.Pos);

            Ray ray = rayCamera.ScreenPointToRay(curPos);
            if (!Physics.Raycast(ray, out RaycastHit hit, rayCamera.transform.position.y + 10f, layerMask))
            {
                state.Listener?.TouchCanceled();
                state.Listener = null;
                return;
            }

            ITouchListener hitListener;
            if (hit.transform.gameObject.layer == LayerMask.NameToLayer("Ground"))
            {
                if (state.Cylinder == null)
                {
                    state.Cylinder = cylinderPool.Get();
                }
                SetCylinderPosition(state.Cylinder, state.Pos);
                hitListener = state.Cylinder.GetMostNearestObject();
                if (hitListener == null)
                {
                    state.Listener?.TouchCanceled();
                    state.Listener = null;
                    return;
                }
            }
            else
            {
                hitListener = hit.transform.GetComponentInParent<ITouchListener>();
                if (hitListener == null)
                {
                    state.Listener?.TouchCanceled();
                    state.Listener = null;
                    return;
                }
                // Keep cylinder alive for entire touch lifetime
            }

            if (IsAllowedByAllBlockers(hitListener.ListenerName))
            {
                if (state.Listener != hitListener)
                {
                    state.Listener?.TouchCanceled();
                    state.Listener = hitListener;
                }

                hitListener.TouchMoved(state.StartPos, state.Pos, state.Delta);
            }
        }

        private void TouchEnded(UnityEngine.InputSystem.EnhancedTouch.Touch touch)
        {
            if (!activeTouches.TryGetValue(touch.touchId, out var state))
            {
                return;
            }

            Vector2 touchPos = touch.screenPosition;
            state.Pos = touchPos;
            state.Delta = Vector2.zero;

            // Final cylinder position for this touch
            SetCylinderPosition(state.Cylinder, state.Pos);

            Ray ray = rayCamera.ScreenPointToRay(touchPos);
            if (!Physics.Raycast(ray, out RaycastHit hit, rayCamera.transform.position.y + 10f, layerMask))
            {
                state.Listener?.TouchCanceled();
                state.Listener = null;
                cylinderPool.Release(state.Cylinder);
                state.Cylinder = null;
                activeTouches.Remove(touch.touchId);
                return;
            }

            ITouchListener hitListener;
            if (hit.transform.gameObject.layer == LayerMask.NameToLayer("Ground"))
            {
                hitListener = state.Cylinder.GetMostNearestObject();
                if (hitListener == null)
                {
                    state.Listener?.TouchCanceled();
                    state.Listener = null;
                    cylinderPool.Release(state.Cylinder);
                    state.Cylinder = null;
                    activeTouches.Remove(touch.touchId);
                    return;
                }
            }
            else
            {
                hitListener = hit.collider.GetComponentInParent<ITouchListener>();
                if (hitListener == null)
                {
                    state.Listener?.TouchCanceled();
                    state.Listener = null;
                    cylinderPool.Release(state.Cylinder);
                    state.Cylinder = null;
                    activeTouches.Remove(touch.touchId);
                    return;
                }
            }

            if (IsAllowedByAllBlockers(hitListener.ListenerName))
            {
                if (state.Listener != hitListener)
                {
                    state.Listener?.TouchCanceled();
                    state.Listener = null;
                }

                hitListener.TouchEnded(state.StartPos, state.Pos);
                foreach (var blocker in _blockers)
                {
                    blocker.OnClicked(hitListener.ListenerName);
                }
            }
            cylinderPool.Release(state.Cylinder);
            state.Cylinder = null;
            activeTouches.Remove(touch.touchId);
        }

        private void ApplyModifiedTouchListeners()
        {
            if (willAddListeners.Count == 0 && willRemoveListeners.Count == 0)
            {
                return;
            }

            for (var i = 0; i < willAddListeners.Count; i++)
            {
                managedListeners.Add(willAddListeners[i]);
            }

            willAddListeners.Clear();

            for (var i = 0; i < willRemoveListeners.Count; i++)
            {
                for (var j = 0; j < managedListeners.Count; j++)
                {
                    if (managedListeners[j] == willRemoveListeners[i])
                    {
                        managedListeners[j] = null;
                        break;
                    }
                }
            }

            willRemoveListeners.Clear();
            managedListeners.RemoveAll(x => x == null);
            managedListeners.Sort((x, y) => (int) (y.TouchPriority - x.TouchPriority));
        }

        private bool IsPointerOverUIObject(Vector2 touchPos)
        {
            var eventDataCurrentPosition = new PointerEventData(EventSystem.current)
            {
                position = touchPos,
            };
            using PooledObject<List<RaycastResult>> _ = ListPool<RaycastResult>.Get(out List<RaycastResult> results);
            EventSystem.current.RaycastAll(eventDataCurrentPosition, results);
            return results.Count > 0;
        }

        public static float GetDragThreshold(float dragThresholdInCm)
        {
            float dpi = Screen.dpi;
            if (dpi <= 0)
            {
                dpi = 160f; // Fallback DPI
            }

            return Mathf.RoundToInt(dragThresholdInCm / 2.54f * dpi);
        }
    }
}
