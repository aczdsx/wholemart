using System.Collections.Generic;
using CookApps.Inspector;
using UnityEngine;

namespace WholeMart.InGame.Touch
{
    public class TouchCorrectionCylinder : MonoBehaviour
    {
        private Transform cachedTr;
        public Transform CachedTr => cachedTr;
        [SerializeField] private List<Collider> colliders = new ();

        private void Awake()
        {
            cachedTr = transform;
        }

        public void OnTriggerEnter(Collider other)
        {
            var comp = other.gameObject.GetComponentInParent<ITouchListener>();
            if (comp == null)
                return;

            colliders.Add(other);
        }

        public void OnTriggerExit(Collider other)
        {
            var comp = other.gameObject.GetComponentInParent<ITouchListener>();
            if (comp == null)
                return;

            colliders.Remove(other);
        }

        // 실린더의 중심축에서 가장 가까운 오브젝트를 반환
        public ITouchListener GetMostNearestObject()
        {
            colliders.RemoveAll(x =>
            {
                return x == null || x.enabled == false;
            });

            Vector3 cylinderPosition = cachedTr.position;
            Vector3 cylinderForward = cachedTr.forward;

            Collider closest = null;
            float minDistance = float.MaxValue;

            foreach (var collider in colliders)
            {
                // TODO: 중심축을 기준으로 거리를 계산하는 로직 개선
                Vector3 surfacePoint = collider.ClosestPoint(cylinderPosition);
                Vector3 toSurface = surfacePoint - cylinderPosition;
                Vector3 axisPoint = cylinderPosition + Vector3.Project(toSurface, cylinderForward);

                float radialDistance = Vector3.Distance(surfacePoint, axisPoint);

                if (radialDistance < minDistance)
                {
                    minDistance = radialDistance;
                    closest = collider;
                }
            }

            if (closest == null)
                return null;

            return closest.gameObject.GetComponentInParent<ITouchListener>();
        }

        public void Clear()
        {
            colliders.Clear();
        }
    }
}
