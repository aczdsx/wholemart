using Cysharp.Text;
using RabbitDog.UIExtensions;
using TMPro;
using UnityEngine;

namespace WholeMart.Common
{
    public class BMSlider : RDSlider
    {
        [SerializeField] private TMP_Text text;
        
        public void SetValue(float cur, float max, string customText = null)
        {
            Value = cur / max;
            if (text != null)
            {
                if (!string.IsNullOrEmpty(customText))
                {
                    text.text = customText;
                }
                else
                {
                    text.SetTextFormat("{0}/{1}", cur, max);
                }
            }
        }
    }
}
