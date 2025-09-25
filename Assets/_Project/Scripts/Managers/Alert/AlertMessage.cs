using PrimeTween;
using UnityEngine;
using TMPro;
using RabbitDog;

public class AlertMessage : CachedMonoBehaviour
{
    [SerializeField] TextMeshProUGUI alertText;
    [SerializeField] RectTransform alertRectTr;
    [SerializeField] CanvasGroup alertGroup;

    public string Message { get; private set; }
    Sequence seq;

    protected override void OnDestroy()
    {
        base.OnDestroy();
        if (seq.isAlive)
        {
            seq.Stop();
        }
    }

    public void Show(string message, Color color)
    {
        if (seq.isAlive)
        {
            seq.Stop();
        }

        Message = message;
        alertText.text = message;
        alertText.color = color;
        alertGroup.alpha = 0f;
        alertRectTr.anchoredPosition = new Vector2(0, -50f);
        seq = Sequence.Create()
            .Chain(Tween.Alpha(alertGroup, 1f, 0.5f))
            .Insert(0, Tween.UIAnchoredPositionY(alertRectTr, 0f, 0.5f, Ease.OutSine))
            .ChainDelay(1f)
            .Chain(Tween.Alpha(alertGroup, 0f, 0.5f))
            .Insert(2f, Tween.UIAnchoredPositionY(alertRectTr, 50f, 0.5f, Ease.OutSine))
            .OnComplete(this, self =>
            {
                self.AnimationEndCallback();
            });
    }

    void AnimationEndCallback()
    {
        Message = null;
        AlertMessageManager.Instance.Return(this);
    }
}
