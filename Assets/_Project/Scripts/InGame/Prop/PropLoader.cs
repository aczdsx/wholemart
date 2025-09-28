      
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using RabbitDog;
using RabbitDog.Utility;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace WholeMart.InGame.Prop
{
    public class PropLoader : Singleton<PropLoader>
    {
        private Dictionary<PropType, AsyncOperationHandle<GameObject>> propHandles = new ();

        public async Awaitable LoadProps(IStageInfo stage)
        {
            var propTypes = stage.StagePropList.Select(x => x.propType);
            await LoadProps(propTypes);
        }
        
        public async Awaitable LoadProps(IEnumerable<PropType> propTypes)
        {
            var listCurrentHandles = new List<AsyncOperationHandle<GameObject>>();
            foreach (var propType in propTypes)
            {
                var propName = propType.GetPropPrefabPath();
                if (propHandles.ContainsKey(propType))
                    continue;

                var handle = Addressables.LoadAssetAsync<GameObject>(propName);
                propHandles.Add(propType, handle);
                listCurrentHandles.Add(handle);
            }

            foreach (var handle in listCurrentHandles)
            {
                await handle.WaitUntilDone();
            }
        }
        
        public void UnloadAllProps()
        {
            foreach (var handle in propHandles.Values)
            {
                handle.Release();
            }
            propHandles.Clear();
        }

        public GameObject GetPropPrefab(PropType propType)
        {
            if (propHandles.TryGetValue(propType, out var propPrefab))
            {
                return propPrefab.Result;
            }

            Debug.LogError($"Not found prop prefab {propType}");
            return null;
        }
    }
}
