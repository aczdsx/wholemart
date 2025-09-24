using System;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace WholeMart.Pool
{
    public abstract class GameObjectPool
    {
        protected virtual bool IsInitialized { get; }
        public virtual async Awaitable WaitForInitialize()
        {
            while (!IsInitialized)
                await Awaitable.NextFrameAsync();
        }

        public abstract bool ReleasePool();
    }

    public class GameObjectPool<T> : GameObjectPool where T : Component
    {
        private AsyncOperationHandle<GameObject> handle;
        private GameObject prefab;
        private IObjectPool<T> pool;

        protected override bool IsInitialized => initializeCount > 0;
        private int initializeCount = 0;
        private int maxCapacity = int.MaxValue / 2;
        private int currentCapacity = 0;

        public void ForceFakeInitialize()
        {
            initializeCount = 1;
        }

        public void Initialize(AsyncOperationHandle<GameObject> handle, int maxCapacity = int.MaxValue / 2)
        {
            initializeCount++;
            if (initializeCount > 1)
            {
                // Debug.Log($"Pool {typeof(T)} already initialized! {initializeCount} times!");
                return;
            }
            if (maxCapacity <= 0)
                maxCapacity = int.MaxValue / 2;
            this.maxCapacity = maxCapacity;
            currentCapacity = this.maxCapacity;
            this.handle = handle;
            prefab = handle.Result;
            var component = prefab.GetComponent<T>();
            if (component == null)
                throw new Exception($"{typeof(T)} Pool given Prefab does not have {typeof(T)}!!");

            pool = new LinkedPool<T>(CreatePooledItem, null, OnReturnedToPool, OnDestroyPoolObject);
        }

        public override bool ReleasePool()
        {
            initializeCount--;
            if (initializeCount > 0)
            {
                // Debug.Log($"Pool {typeof(T)} is not cleared! {initializeCount} times!");
                return false;
            }
            pool?.Clear();
            pool = null;
            maxCapacity = int.MaxValue / 2;
            currentCapacity = 0;
            prefab = null;
            handle.Release();
            return true;
        }

        private T CreatePooledItem()
        {
            var go = Object.Instantiate(prefab);
            return go.GetComponent<T>();
        }

        // Called when an item is returned to the pool using Release
        private void OnReturnedToPool(T obj)
        {
            if (obj == null)
                return;

            obj.gameObject.SetActive(false);
            obj.transform.SetParent(UnityPoolTransformProvider.Instance.PoolTr, false);
        }

        // If the pool capacity is reached then any items returned will be destroyed.
        // We can control what the destroy behavior does, here we destroy the GameObject.
        private void OnDestroyPoolObject(T obj)
        {
            if (!Application.isPlaying)
                return;
            Object.Destroy(obj.gameObject);
        }

        public T Get(Transform parent)
        {
            if (initializeCount <= 0)
                return null;
            if (currentCapacity <= 0)
                return null;
            if (pool == null)
                return null;

            currentCapacity--;
            var poolObj = pool.Get();
            if (ReferenceEquals(parent, null))
            {
                Scene activeScene = SceneManager.GetActiveScene();
                poolObj.transform.SetParent(null);
                SceneManager.MoveGameObjectToScene(poolObj.gameObject, activeScene);
            }
            else
            {
                poolObj.transform.SetParent(parent, false);
            }
            poolObj.gameObject.SetActive(true);
            return poolObj;
        }

        public void Return(T poolObj)
        {
            if (initializeCount <= 0)
            {
                Object.Destroy(poolObj.gameObject);
                return;
            }

            currentCapacity++;
            if (maxCapacity < currentCapacity)
            {
                currentCapacity = maxCapacity;
                Object.Destroy(poolObj.gameObject);
                return;
            }
            pool.Release(poolObj);
        }
    }
}
