using System;
using UnityEngine;

namespace WholeMart.InGame.Prop
{
    public class PropBase : MonoBehaviour
    {
        [SerializeField] protected Renderer propRenderer;
        [SerializeField] protected Rigidbody propRigidbody;
        [SerializeField] protected Collider propCollider;
        [SerializeField] protected PropType propType = PropType.None;

        protected InGameContext _context;

        public PropType PropType => propType;
        public Transform CachedTr { get; private set; }

        public virtual void Awake()
        {
            CachedTr = transform;
        }

        public void SetContext(InGameContext context)
        {
            _context = context;
        }

        protected virtual void OnDestroy()
        {
            CachedTr = null;
        }

        public void DisablePhysics()
        {
            propRigidbody.isKinematic = true;
            propRigidbody.useGravity = false;
            propCollider.enabled = false;
        }

        public void EnablePhysics()
        {
            propRigidbody.isKinematic = false;
            propRigidbody.useGravity = true;
            propCollider.enabled = true;
        }
    }
}
