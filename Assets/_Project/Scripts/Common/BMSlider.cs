using Cysharp.Text;
using RabbitDog.UIExtensions;
using TMPro;
using UnityEngine;

namespace WholeMart.Common
{
    public class BMSlider : RDSlider
    {
        [SerializeField] private TMP_Text text;
        
        public void SetValue(float cur, float max, bool isClearText = false)
        {
            Value = cur / max;
            if (text != null)
            {
                if (isClearText)
                {
                    text.text = string.Empty;
                }
                else
                {
                    text.SetTextFormat("{0}/{1}", cur, max);
                }
            }
        }
    }
}
