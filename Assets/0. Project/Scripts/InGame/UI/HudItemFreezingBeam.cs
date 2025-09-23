using TMPro;
using UnityEngine;

namespace WholeMart.InGame.UI
{
    [ExecuteInEditMode]
    public class HudItemFreezingBeam : MonoBehaviour
    {
        [SerializeField] private RectTransform oneDirectionGauge;
        [SerializeField] private RectTransform twoDirectionGauge;
        [SerializeField] private TMP_Text remainTimeText;

        [Range(0, 1)] [SerializeField] private float value;

#if UNITY_EDITOR
        private void Update()
        {
            if (!Application.isPlaying)
                UpdateGauge();
        }
#endif

        public void SetValue(float totalTime, float remainTime)
        {
            value = Mathf.Clamp01((totalTime - remainTime) / totalTime);
            if (remainTimeText)
                remainTimeText.text = remainTime.ToString("00");
            UpdateGauge();
        }

        private void UpdateGauge()
        {
            UpdateGaugeOneDirection();
            UpdateGaugeTwoDirection();
        }

        private void UpdateGaugeOneDirection()
        {
            if (oneDirectionGauge == null)
                return;

            oneDirectionGauge.anchorMax = new Vector2(1 - value, oneDirectionGauge.anchorMax.y);
        }

        private void UpdateGaugeTwoDirection()
        {
            if (twoDirectionGauge == null)
                return;

            var half = value * 0.5f;
            var newMin = 0 + half;
            var newMax = 1 - half;

            twoDirectionGauge.anchorMin = new Vector2(newMin, twoDirectionGauge.anchorMin.y);
            twoDirectionGauge.anchorMax = new Vector2(newMax, twoDirectionGauge.anchorMax.y);
        }
    }
}
