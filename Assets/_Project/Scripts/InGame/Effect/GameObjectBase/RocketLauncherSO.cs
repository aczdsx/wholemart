using System;
using System.Collections.Generic;
using RabbitDog.Utility;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Rendering;
using UnityEngine.ResourceManagement.AsyncOperations;
using WholeMart.InGame.Prop;

namespace WholeMart.InGame.Effects
{
    [CreateAssetMenu(fileName = "RocketLauncherData", menuName = "WholeMart/Rocket Launcher ScriptableObject", order = 1)]
    public class RocketLauncherSO : ScriptableObject
    {
        public AssetReferenceGameObject rocketRef;
        public float launchInterval = 0.1f;
    }

    public enum RocketType
    {
        Default = 0,
        Ad = 1,
    }

    public class RocketLauncher : IDisposable
    {

        private static AsyncOperationHandle<RocketLauncherSO> defaultLauncherSO;
        private static AsyncOperationHandle<RocketLauncherSO> adLauncherSO;
        private AsyncOperationHandle<GameObject>[] rockets;

        private RocketType rocketType = RocketType.Default;
        private Vector3 launchPosition;
        private Quaternion launchRotation;

        public RocketLauncher(RocketType type)
        {
            rocketType = type;
        }

        public static RocketLauncher Create(int targetCount, RocketType type)
        {
            var launcher = new RocketLauncher(type);
            launcher.CreateRockets(targetCount).Forget();
            return launcher;
        }

        public void Dispose()
        {
            if (rockets != null)
            {
                foreach (var rocket in rockets)
                {
                    if (rocket.IsValid())
                    {
                        if (rocket.IsDone)
                        {
                            UnityEngine.Object.Destroy(rocket.Result);
                        }
                        rocket.Release();
                    }
                }
                rockets = null;
            }
        }

        private async Awaitable CreateRockets(int targetCount)
        {
            if (!defaultLauncherSO.IsValid())
            {
                defaultLauncherSO = Addressables.LoadAssetAsync<RocketLauncherSO>("Data/RocketLauncherData.asset");
            }
            if (!adLauncherSO.IsValid())
            {
                adLauncherSO = Addressables.LoadAssetAsync<RocketLauncherSO>("Data/AdRocketLauncherData.asset");
            }
            await defaultLauncherSO.WaitUntilDone();
            await adLauncherSO.WaitUntilDone();

            rockets = new AsyncOperationHandle<GameObject>[targetCount];
            for (int i = 0; i < targetCount; i++)
            {
                if (rocketType == RocketType.Default)
                    rockets[i] = defaultLauncherSO.Result.rocketRef.InstantiateAsync(Vector3.zero, Quaternion.identity);
                else
                    rockets[i] = adLauncherSO.Result.rocketRef.InstantiateAsync(Vector3.zero, Quaternion.identity);
                rockets[i].Completed += handle => handle.Result.SetActive(false);
            }
        }

        public void SetTargets(List<InGameNormalProp> targets)
        {
            for (var i = 0; i < rockets.Length; i++)
            {
                rockets[i].Result.GetComponent<RocketCurveMover>().SetTarget(targets[i]);
            }
        }

        public void LaunchStart(Transform launchPoint)
        {
            if (rockets == null || rockets.Length == 0)
            {
                return;
            }

            launchPosition = launchPoint.position;
            launchRotation = launchPoint.rotation;

            LaunchSequentiallyAsync().Forget();
        }

        private async Awaitable LaunchSequentiallyAsync()
        {
            using var _ = ListPool<Awaitable>.Get(out var awaitables);
            foreach (var rocket in rockets)
            {
                rocket.Result.transform.position = launchPosition;
                rocket.Result.transform.rotation = launchRotation;
                rocket.Result.SetActive(true);

                var mover = rocket.Result.GetComponent<RocketCurveMover>();
                awaitables.Add(mover.Launch());
                if (rocketType == RocketType.Default)
                    await Awaitable.WaitForSecondsAsync(defaultLauncherSO.Result.launchInterval);
                else
                    await Awaitable.WaitForSecondsAsync(adLauncherSO.Result.launchInterval);
            }

            foreach (var awaitable in awaitables)
            {
                await awaitable;
            }

            Dispose();
        }
    }
}
