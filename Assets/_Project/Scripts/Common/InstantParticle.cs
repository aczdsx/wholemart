using System;
using R3;
using R3.Triggers;
using RabbitDog;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using UnityEngine;
using UnityEngine.AddressableAssets;

[Serializable]
public class InstantParticle
{
    [SerializeField] private AssetReferenceGameObject particleRef;

    private ParticleSystem particle;
    private float duration;

    public async Awaitable Ready(Transform parent)
    {
        if (!particleRef.RuntimeKeyIsValid())
            return;

        if (parent == null)
            parent = SceneUILayerManager.Instance.FloatingNode;
        var handle = particleRef.InstantiateAsync(parent);
        await handle.WaitUntilDone();
        handle.Result.SetActive(false);
        particle = handle.Result.GetComponent<ParticleSystem>();
        particle.OnDestroyAsObservable().Subscribe(handle, (_, h) => h.Release());
        duration = particle.main.duration;
    }
    
    public void Play()
    {
        Play(Vector2.zero);
    }
    
    public void Play(Vector3 position)
    {
        if (particle == null)
        {
            Debug.LogError("InstantParticle: Particle system not loaded. Call Ready() first.");
            return;
        }
        
        particle.transform.position = position;
        particle.gameObject.SetActive(true);
        particle.Play();
    }
}
