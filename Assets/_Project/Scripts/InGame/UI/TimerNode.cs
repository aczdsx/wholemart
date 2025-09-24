using System;
using Cysharp.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WholeMart.InGame.UI
{
    public class TimerNode : MonoBehaviour
    {
        [SerializeField] private TMP_Text timer;
        [SerializeField] private Slider timerGauge;

        private bool isActivate = false;
        private InGameContext context;
        private RectTransform cachedRectTr;
        public RectTransform CachedRectTr => cachedRectTr;

        public void Awake()
        {
            cachedRectTr = GetComponent<RectTransform>();
        }

        public void Initialize(InGameContext context)
        {
            this.context = context;
            IStageInfo stageInfo = context.EnterInfo.StageInfo;
            gameObject.SetActive(true);
            timerGauge.maxValue = stageInfo.TimeLimitSec;
            timerGauge.value = stageInfo.TimeLimitSec;
            isActivate = true;
            UpdateTimer(stageInfo.TimeLimitSec);
        }

        public void Reset()
        {
            isActivate = false;
            context = null;
        }

        private float elapsedTime = 0;
        public void Update()
        {
            if (!isActivate)
                return;


            elapsedTime += Time.deltaTime;
            if (elapsedTime >= 0.1f)
            {
                elapsedTime = 0;
                UpdateTimer(context.LimitTime);
            }
        }

        public void UpdateTimer(float timeLeft)
        {
            int limitTime = Mathf.FloorToInt(timeLeft);
            timer.SetTextFormat("{0:00}:{1:00}", limitTime / 60, limitTime % 60);
            float maxTime = context.EnterInfo.StageInfo.TimeLimitSec;
            timerGauge.value = Mathf.Clamp(limitTime, 0, maxTime);
        }
    }
}
