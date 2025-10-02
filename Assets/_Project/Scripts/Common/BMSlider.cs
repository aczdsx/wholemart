using Cysharp.Text;
using RabbitDog.UIExtensions;
using TMPro;
using UnityEngine;

namespace WholeMart.Common
{
    public class BMSlider : RDSlider
    {
        [SerializeField] private TMP_Text text;
        [SerializeField] private string format = "{0:N0}/{1:N0}";
        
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
                    text.SetTextFormat(format, cur, max);
                }
            }
        }
    }
}
