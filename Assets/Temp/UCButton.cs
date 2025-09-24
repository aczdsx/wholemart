using System;
using UnityEngine;
using UnityEngine.EventSystems;
using Button = UnityEngine.UI.Button;
using Ease = PrimeTween.Ease;
using Sequence = PrimeTween.Sequence;
using Tween = PrimeTween.Tween;

public class UCButton : Button
{
    #region field - serialized

    [SerializeField] private bool isKeepClick = false;
    [SerializeField] private eButtonPressType pressType = eButtonPressType.Jelly;
    [SerializeField] private float pressJellyMin = 0.9f;
    [SerializeField] private float pressJellyMax = 1.1f;

    [SerializeField] private AnimationCurve pressCurveX = AnimationCurve.EaseInOut(0, 1, 0.2f, 0.97f);
    [SerializeField] private AnimationCurve pressCurveY = AnimationCurve.EaseInOut(0, 1, 0.2f, 0.97f);
    [SerializeField] private AnimationCurve releaseCurveX = AnimationCurve.EaseInOut(0, 0.97f, 0.2f, 1f);
    [SerializeField] private AnimationCurve releaseCurveY = AnimationCurve.EaseInOut(0, 0.97f, 0.2f, 1f);

    #endregion


    #region field - normal

    public enum eButtonPressType { Jelly, Scale, None }
    public eButtonPressType PressType => pressType;
    public bool IsLongPressing { get; private set; } = false;

    private const float KEEP_PRESS_CLICK_TIME = 0.05f;
    private const float KEEP_DELAY_TIME = 0.3f;
    private const float JELLY_GAP_DURATION = 0.1f;

    private bool _isPress = false;
    private bool _isCancel = false;

    private int _keepCount = 0;
    private float _checkDelayKeepTime = 0;
    private float _checkPressTime = 0f;

    private Sequence _sequence;
    private Transform _trButton;
    private Vector3 _targetScale;
    private Vector3 _originScale;

    #endregion

    #region Button override

    public override void OnPointerDown(PointerEventData eventData)
    {
        base.OnPointerDown(eventData);

        Animate();

        _isPress = true;
        _isCancel = false;

        SoundManager.PlayClick();
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        base.OnPointerUp(eventData);
        BackToNormal();
        ResetClick();
    }

    public override void OnPointerExit(PointerEventData eventData)
    {
        base.OnPointerExit(eventData);
        BackToNormal();
        ResetClick();
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        var goName = gameObject.name;

        if (_keepCount == 0 && !_isCancel)
        {
            base.OnPointerClick(eventData);
            SoundManager.PlayClick();
        }

        ResetClick();
    }

    #endregion


    #region public

    public void Cancel()
    {
        _isCancel = true;
        ResetClick();
    }

    #endregion


    #region protected

    #endregion


    #region private

    private Transform GetTransform()
    {
        if (_trButton == null)
            _trButton = gameObject.transform;

        return _trButton;
    }
    private void PlayScaleAnimation()
    {
    }

    private void PlayJellyAnimation()
    {
        KillAnimation();

        _sequence.Stop();
        _sequence = Sequence.Create(useUnscaledTime: true);

        _targetScale = new Vector3(_originScale.x * 0.9f, _originScale.y * 0.9f, 1f);
        _sequence.Chain(Tween.Scale(GetTransform(), _targetScale, JELLY_GAP_DURATION, Ease.OutCubic));


    }

    private void BackToNormal()
    {
        KillAnimation();

    }

    private void KillAnimation()
    {
        _sequence.Stop();
    }

    private bool CanFirstDelayKeep()
    {
        if (_checkDelayKeepTime < KEEP_DELAY_TIME)
        {
            _checkDelayKeepTime += Time.unscaledDeltaTime;
            return false;
        }

        return true;
    }

    private void UpdateKeepClick()
    {
        if (_isPress && isKeepClick && !_isCancel)
        {
            if (!CanFirstDelayKeep()) return;

            IsLongPressing = true;

            if (_checkPressTime < KEEP_PRESS_CLICK_TIME)
            {
                _checkPressTime += Time.unscaledDeltaTime;
            }
            else
            {
                _keepCount++;
                _checkPressTime = 0f;

                if (_keepCount <= 30) _keepCount++;
                if (_keepCount <= 60) _keepCount++;
                if (_keepCount <= 120) _keepCount++;
                if (_keepCount <= 150) _keepCount++;
                if (_keepCount <= 180) _keepCount++;
                if (_keepCount <= 240) _keepCount++;
                if (_keepCount <= 500) _keepCount += _keepCount / 10;

                for (var it = 0; it <= _keepCount / 60; it++)
                {
                    onClick?.Invoke();
                }

                KillAnimation();
                GetTransform().localScale = _originScale;
                Animate();
            }
        }
        else
        {
            IsLongPressing = false;
        }
    }

    private void ResetClick()
    {
        _isPress = false;
        _keepCount = 0;
        _checkDelayKeepTime = 0f;
        _checkPressTime = 0f;

        IsLongPressing = false;
    }

    private void Animate()
    {
        switch (pressType)
        {
            case eButtonPressType.Scale: PlayScaleAnimation(); break;
            case eButtonPressType.Jelly: PlayJellyAnimation(); break;
        }
    }

    #endregion


    #region lifecycle

    protected override void Awake()
    {
        base.Awake();

        if (Application.isPlaying)
        {
            _originScale = GetTransform().localScale;
        }
    }

    protected override void Start()
    {
        base.Start();
        transition = Transition.None;
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        ResetClick();

        if (Application.isPlaying)
        {
            BackToNormal();
        }
    }

    protected override void OnDisable()
    {
        ResetClick();

        base.OnDisable();
    }

    protected virtual void Update()
    {
        UpdateKeepClick();
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }

    #endregion
}
