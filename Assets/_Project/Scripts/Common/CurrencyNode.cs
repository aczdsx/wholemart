using RabbitDog;
using RabbitDog.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WholeMart.Common
{
    public class CurrencyNode : CachedMonoBehaviour
    {
        [SerializeField] Image iconImage;
        [SerializeField] private TMP_Text countText;
        private AssetType assetType;
        
        public void SetUp(AssetType assetType, int count)
        {
            countText.text = count.ToCommaString();
        }
    }
}
