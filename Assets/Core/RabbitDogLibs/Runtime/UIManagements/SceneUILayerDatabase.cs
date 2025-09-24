using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Pool;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace RabbitDog.UIManagements
{
    public abstract class SceneUILayerDatabase
    {
        protected Dictionary<string, SceneData> sceneDataDict;

        public Dictionary<string, SceneData> SceneDataDict => sceneDataDict;
        
        protected Dictionary<Type, UILayerData> uiLayerDataDict;
        public Dictionary<Type, UILayerData> UILayerDataDict => uiLayerDataDict;
        
        private Dictionary<Type, List<AsyncOperationHandle>> preloadAddressablesDict = new ();

        public abstract Sprite GetDimLayerSprite();
        
        protected SceneUILayerDatabase()
        {
            SceneUILayerManager.OnUITransitionEvent += OnUITransitionEvent;
        }

        ~SceneUILayerDatabase()
        {
            SceneUILayerManager.OnUITransitionEvent -= OnUITransitionEvent;
        }
        
        private void OnUITransitionEvent(UILayerTransition transition, string key, UILayer uiLayer)
        {
            if (transition == UILayerTransition.EnterFinished)
            {
                // Retain preload addressables
                if (!preloadAddressablesDict.ContainsKey(uiLayer.GetType()) &&
                    uiLayerDataDict.TryGetValue(uiLayer.GetType(), out var data))
                {
                    if (data.PreloadAddressableNames == null)
                        return;

                    var handles = ListPool<AsyncOperationHandle>.Get();
                    foreach (var addressableName in data.PreloadAddressableNames)
                    {
                        var handle = Addressables.LoadAssetAsync<GameObject>(addressableName);
                        handles.Add(handle);
                        preloadAddressablesDict.Add(uiLayer.GetType(), handles);
                    }
                }
            }
            
            if (transition == UILayerTransition.ExitFinished)
            {
                // Release preload addressables
                if (preloadAddressablesDict.Remove(uiLayer.GetType(), out var handles))
                {
                    foreach (var handle in handles)
                    {
                        handle.Release();
                    }
                }
            }
        }
    }
}
