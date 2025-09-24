using System.Collections.Generic;
using UnityEngine;
using WholeMart.InGame.Prop;

namespace WholeMart.InGame
{
    public class Ground : MonoBehaviour
    {
        [SerializeField] private RigidbodyConstraints _freezeAxes = RigidbodyConstraints.FreezeRotation;
        [SerializeField] private float _angularDampingOnContact = 8f;
        [SerializeField] private bool _zeroAngularVelocityOnStay = false;

        private struct SavedState
        {
            public RigidbodyConstraints Constraints;
            public float AngularDamping;
        }

        private readonly Dictionary<Rigidbody, SavedState> _saved = new Dictionary<Rigidbody, SavedState>();
        private readonly Dictionary<Rigidbody, int> _contactCounts = new Dictionary<Rigidbody, int>();

        private void OnCollisionEnter(Collision collision)
        {
            if (!enabled)
                return;

            var rb = collision.rigidbody != null ? collision.rigidbody : collision.gameObject.GetComponentInParent<Rigidbody>();
            if (rb == null) return;

            var isProp = rb.GetComponentInParent<PropBase>() != null;
            if (!isProp) return;

            if (!_saved.ContainsKey(rb))
            {
                _saved[rb] = new SavedState { Constraints = rb.constraints, AngularDamping = rb.angularDamping };
            }

            if (_contactCounts.TryGetValue(rb, out var count))
                _contactCounts[rb] = count + 1;
            else
                _contactCounts[rb] = 1;

            rb.constraints = _saved[rb].Constraints | _freezeAxes;
            rb.angularDamping = _angularDampingOnContact;
        }

        private void OnCollisionStay(Collision collision)
        {
            if (!enabled)
                return;

            if (!_zeroAngularVelocityOnStay) return;
            var rb = collision.rigidbody != null ? collision.rigidbody : collision.gameObject.GetComponentInParent<Rigidbody>();
            if (rb == null) return;
            var isProp = rb.GetComponentInParent<PropBase>() != null;
            if (!isProp) return;
            rb.angularVelocity = Vector3.zero;
        }

        private void OnCollisionExit(Collision collision)
        {
            if (!enabled)
                return;

            var rb = collision.rigidbody != null ? collision.rigidbody : collision.gameObject.GetComponentInParent<Rigidbody>();
            if (rb == null) return;
            if (!_saved.ContainsKey(rb)) return;

            if (_contactCounts.TryGetValue(rb, out var count))
            {
                count -= 1;
                if (count <= 0)
                {
                    _contactCounts.Remove(rb);
                    var state = _saved[rb];
                    rb.constraints = state.Constraints;
                    rb.angularDamping = state.AngularDamping;
                    _saved.Remove(rb);
                }
                else
                {
                    _contactCounts[rb] = count;
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!enabled)
                return;

            var rb = other.attachedRigidbody != null ? other.attachedRigidbody : other.GetComponentInParent<Rigidbody>();
            if (rb == null) return;

            var isProp = rb.GetComponentInParent<PropBase>() != null;
            if (!isProp) return;

            if (!_saved.ContainsKey(rb))
            {
                _saved[rb] = new SavedState { Constraints = rb.constraints, AngularDamping = rb.angularDamping };
            }

            if (_contactCounts.TryGetValue(rb, out var count))
                _contactCounts[rb] = count + 1;
            else
                _contactCounts[rb] = 1;

            rb.constraints = _saved[rb].Constraints | _freezeAxes;
            rb.angularDamping = _angularDampingOnContact;
        }

        private void OnTriggerStay(Collider other)
        {
            if (!enabled)
                return;

            if (!_zeroAngularVelocityOnStay) return;
            var rb = other.attachedRigidbody != null ? other.attachedRigidbody : other.GetComponentInParent<Rigidbody>();
            if (rb == null) return;
            var isProp = rb.GetComponentInParent<PropBase>() != null;
            if (!isProp) return;
            rb.angularVelocity = Vector3.zero;
        }

        private void OnTriggerExit(Collider other)
        {
            if (!enabled)
                return;

            var rb = other.attachedRigidbody != null ? other.attachedRigidbody : other.GetComponentInParent<Rigidbody>();
            if (rb == null) return;
            if (!_saved.ContainsKey(rb)) return;

            if (_contactCounts.TryGetValue(rb, out var count))
            {
                count -= 1;
                if (count <= 0)
                {
                    _contactCounts.Remove(rb);
                    var state = _saved[rb];
                    rb.constraints = state.Constraints;
                    rb.angularDamping = state.AngularDamping;
                    _saved.Remove(rb);
                }
                else
                {
                    _contactCounts[rb] = count;
                }
            }
        }

        private void OnDisable()
        {
            // Restore any bodies still tracked when this ground is disabled
            foreach (var kv in _saved)
            {
                var rb = kv.Key;
                if (rb == null) continue;
                var state = kv.Value;
                rb.constraints = state.Constraints;
                rb.angularDamping = state.AngularDamping;
            }
            _saved.Clear();
            _contactCounts.Clear();
        }
    }
}
