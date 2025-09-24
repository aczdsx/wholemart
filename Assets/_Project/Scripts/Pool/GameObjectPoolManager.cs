using System;
using System.Collections.Generic;
using RabbitDog.Utility;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace WholeMart.Pool
{
    public enum GameObjectPoolType
    {
        InGamePropMerger,
        InGameWindBlower,
        InGameContinueCleaner,
        InGameContinueTimeBooster,
        InGameTimeObject,
    }

    static class GameObjectPoolAddresses
    {
        public static string GetAddress(this GameObjectPoolType type)
        {
            return type switch
            {
                GameObjectPoolType.InGamePropMerger => "VFX/Prefabs/Fx_Match.prefab",
                GameObjectPoolType.InGameWindBlower => "VFX/Prefabs/Fx_Windblower.prefab",
                GameObjectPoolType.InGameContinueCleaner => "VFX/Prefabs/gameover_slotclean.prefab",
                GameObjectPoolType.InGameContinueTimeBooster => "VFX/Prefabs/Fx_TimeContinue.prefab",
                GameObjectPoolType.InGameTimeObject => "VFX/Prefabs/FX_TimeReward_01.prefab",
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
            };
        }
    }

    public static class GameObjectPoolManager
    {
        private static Dictionary<GameObjectPoolType, GameObjectPool> pools = new ();

        public static void Clear()
        {
            var keys = new List<GameObjectPoolType>(pools.Keys);
            foreach (var key in keys)
            {
                ReleasePool(key).Forget();
            }
        }

        public static async Awaitable PreloadPool<T>(GameObjectPoolType poolType) where T : Component
        {
            await GetPoolAsync<T>(poolType);
        }

        public static async Awaitable<GameObjectPool<T>> GetPoolAsync<T>(GameObjectPoolType poolType) where T : Component
        {
            if (pools.TryGetValue(poolType, out GameObjectPool pool))
            {
                await pool.WaitForInitialize();
                if (pool is GameObjectPool<T> typedPool)
                {
                    return typedPool;
                }

                pool.ReleasePool();
                pools.Remove(poolType);
            }

            var handle = Addressables.LoadAssetAsync<GameObject>(poolType.GetAddress());
            var objectPool = new GameObjectPool<T>();
            pools.Add(poolType, objectPool);
            await handle.WaitUntilDone();
            if (!handle.IsValid())
            {
                objectPool.ForceFakeInitialize();
                var res = await GetPoolAsync<T>(poolType);
                return res;
            }
            objectPool.Initialize(handle);
            return objectPool;
        }

        public static GameObjectPool<T> GetPool<T>(GameObjectPoolType poolType) where T : Component
        {
            if (pools.TryGetValue(poolType, out GameObjectPool pool))
            {
                if (pool is GameObjectPool<T> typedPool)
                {
                    return typedPool;
                }

                pool.ReleasePool();
                pools.Remove(poolType);
            }

            throw new Exception($"No pool found for type {typeof(T)} with pool type {poolType}");
        }

        public static async Awaitable ReleasePool(GameObjectPoolType poolType)
        {
            if (pools.Remove(poolType, out GameObjectPool pool))
            {
                await pool.WaitForInitialize();
                pool.ReleasePool();
            }
        }

        public static async Awaitable ReleasePool(GameObjectPool pool)
        {
            foreach (var kvp in pools)
            {
                if (kvp.Value == pool)
                {
                    pools.Remove(kvp.Key);
                    break;
                }
            }
            await pool.WaitForInitialize();
            pool.ReleasePool();
        }
    }
}
