      
using System.Collections.Generic;
using System.Linq;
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
            foreach (var propType in propTypes)
            {
                var propName = propType.GetPropPrefabPath();
                if (propHandles.ContainsKey(propType))
                    continue;

                var handle = Addressables.LoadAssetAsync<GameObject>(propName);
                propHandles.Add(propType, handle);
            }

            var specialProps = new[]
            {
                PropType.Booster_Rocket, PropType.Booster_Time, PropType.Booster_Rocket_AD,
                PropType.Ticket_1, PropType.Ticket_2, PropType.Ticket_3, PropType.Ticket_4
            };
            foreach (PropType propType in specialProps)
            {
                var propName = propType.GetPropPrefabPath();
                if (string.IsNullOrEmpty(propName))
                    continue;

                var handle = Addressables.LoadAssetAsync<GameObject>(propName);
                propHandles.Add(propType, handle);
            }
        
            foreach (var handle in propHandles.Values)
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
