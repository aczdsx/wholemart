using System.Collections.Generic;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace WholeMart.UI
{
    [RegisterUILayer(UILayerType.Popup, UILayerAddressConstants.PopupShop)]
    public class PopupShop : UILayer
    {
        [SerializeField] private ShopView shopView;

        private readonly List<AsyncOperationHandle<GameObject>> handles = new();
        
        protected override void OnPreEnter(object param)
        {
            base.OnPreEnter(param);
            shopView.Init(false, false);
            TopPanelBar.AddToUILayer(this, TopPanelType.Coin, TopPanelType.Heart).Forget();
            
            var specs = SpecDataManager.Instance.SpecShop.All;
            for (var i = 0; i < specs.Count; i++)
            {
                var spec = specs[i];
                handles.Add(Addressables.LoadAssetAsync<GameObject>($"Prefabs/UI/Pool/Shop/Shop_PackageSlot_{spec.id}.prefab"));
            }
        }
        
        protected override void OnPostExit()
        {
            base.OnPostExit();
            for (var i = 0; i < handles.Count; i++)
            {
                var handle = handles[i];
                if (handle.IsValid())
                {
                    Addressables.Release(handle);
                }
            }
            handles.Clear();
        }
    }
}