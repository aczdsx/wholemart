using UnityEngine;
using System.Collections.Generic;


namespace WholeMart.InGame.Effect
{
    public class WindBlower : MonoBehaviour
    {
        public float windRange = 5f;

        public float zWindMin = 20f;
        public float zWindMax = 40f;
        public float turbulenceStrength = 10f;

        public float liftMin = 10f;
        public float liftMax = 30f;

        public float updateInterval = 0.15f; // ���� �� �л� ó��
        public float activeDuration = 2f;

        public LayerMask targetLayers;
        public int maxAffectCount = 100; // �ϵ�ĸ ����

        private float timer = 0f;
        private float activeTimer = 0f;
        private readonly Collider[] collidersBuffer = new Collider[150];
        private readonly List<Rigidbody> cachedRigidbodies = new List<Rigidbody>();

        private bool _isActive = true;
        public bool IsActive
        {
            get => _isActive;
            set
            {
                if (value && !_isActive)
                    activeTimer = activeDuration;
                _isActive = value;
            }
        }

        void Start()
        {
            if (_isActive)
                activeTimer = activeDuration;
        }

        void FixedUpdate()
        {
            if (!_isActive) return;

            if (activeDuration > 0f)
            {
                activeTimer -= Time.fixedDeltaTime;
                if (activeTimer <= 0f)
                {
                    _isActive = false;
                    return;
                }
            }

            timer += Time.fixedDeltaTime;
            if (timer < updateInterval) return;
            timer = 0f;

            int count = Physics.OverlapSphereNonAlloc(transform.position, windRange, collidersBuffer, targetLayers);
            cachedRigidbodies.Clear();

            for (int i = 0; i < count && cachedRigidbodies.Count < maxAffectCount; i++)
            {
                Rigidbody rb = collidersBuffer[i].attachedRigidbody;
                if (rb != null) cachedRigidbodies.Add(rb);
            }

            foreach (var rb in cachedRigidbodies)
            {
                Vector3 forwardForce = transform.forward * Random.Range(zWindMin, zWindMax);
                Vector3 turbulence = new Vector3(
                    Random.Range(-turbulenceStrength, turbulenceStrength),
                    0f,
                    Random.Range(-turbulenceStrength, turbulenceStrength)
                );

                Vector3 liftForce = Vector3.up * Random.Range(liftMin, liftMax);
                Vector3 totalForce = forwardForce + turbulence + liftForce;

                rb.AddForce(totalForce, ForceMode.VelocityChange);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, windRange);
        }
    }
}
