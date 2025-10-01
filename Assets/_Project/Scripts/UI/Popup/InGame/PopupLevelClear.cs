using System.Collections;
using Cysharp.Text;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using TMPro;
using UnityEngine;
using WholeMart;
using WholeMart.Common;
using WholeMart.InGame;
using WholeMart.UI;

[RegisterUILayer(UILayerType.Popup, UILayerAddressConstants.PopupLevelClear)]
public class PopupLevelClear : UILayer
{
    [SerializeField] private GameObject LogoPanel;
    [SerializeField] private GameObject starPanel;
    [SerializeField] private TMP_Text praiseText;
    [SerializeField] private TMP_Text remainTimeText;
    [SerializeField] private Animator starAnimator;
    [SerializeField] private GameObject buttons;
    [SerializeField] private AnimationEventHandler[] animationEventHandlers;

    private InGameContext _context;

    protected override void OnPreEnter(object param)
    {
        base.OnPreEnter(param);
        _context = param as InGameContext;
        InGameSession.InGameClearProcess(_context);
        UpdateView();
    }

    public void OnClickContinue()
    {
        var nextStageId = UserDataManager.Instance.GetStageData().NextStage;
        if (nextStageId < 3)
        {
            InGameSession.MakeInGameEnterInfo(null, out var enterInfo);
            InGameSession.RestartScene(enterInfo).Forget();
            return;
        }

        InGameSession.EndScene(new LobbyEnterInfo
        {
            enterState = LobbyEnterInfo.EnterState.Win,
            starCount = _context.GetCurrentStarCount()
        }).Forget();
    }

    private void UpdateView()
    {
        LogoPanel.SetActive(false);
        starPanel.SetActive(false);
        buttons.SetActive(false);
        SoundManager.StopBGM();
        SoundManager.PlayBGM("bgm_clear");
        SoundManager.PlaySFX("sfx_ingame_clear");

        var starCount = _context.GetCurrentStarCount();
        praiseText.SetText($"Clear_Text_Star_{starCount}".Localize());
        var remainTime = Mathf.FloorToInt(_context.LimitTime);
        remainTimeText.SetTextFormat("{0:00}:{1:00}", remainTime / 60, remainTime % 60);

        _ = RunAnimationAsync(starCount);
    }

    private bool isAnimationRunning = false;
    private async Awaitable RunAnimationAsync(int starCount)
    {
        isAnimationRunning = true;
        LogoPanel.SetActive(true);
        while (isAnimationRunning)
        {
            await Awaitable.NextFrameAsync();
        }

        // 별연출
        var animKey = $"LevelClear_Star{starCount}";
        SoundManager.PlaySFX($"sfx_ingame_clear_star_{starCount}");
        isAnimationRunning = true;
        starPanel.SetActive(true);
        starAnimator.Play(animKey);
        while (isAnimationRunning)
        {
            await Awaitable.NextFrameAsync();
        }
        buttons.SetActive(true);
    }

    private void OnFrameAnimationEvent(string eventName)
    {
        if (eventName == "AnimationEnd")
        {
            isAnimationRunning = false;
        }

        if (eventName == "HardHaptic")
        {
            HapticPatternsHelper.PlayHardHaptic();
        }
    }

    protected override void Awake()
    {
        base.Awake();
        for (var i = 0; i < animationEventHandlers.Length; i++)
        {
            animationEventHandlers[i].OnEvent += OnFrameAnimationEvent;
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        for (var i = 0; i < animationEventHandlers.Length; i++)
        {
            animationEventHandlers[i].OnEvent -= OnFrameAnimationEvent;
        }
    }

    protected override void OnBackButton(ref bool offPrevUI) { }
}
