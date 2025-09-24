using CookApps.Playgrounds;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

public abstract class MainPanelBase : CachedMonoBehaviour
{
    private const float openDuration = 0.15f;
    private const float closeDuration = 0.1f;
    private Tweener tweener;

    protected virtual void Awake()
    {
        var height = CachedRectTr.rect.height;
        CachedRectTr.anchoredPosition = new Vector2(0, -height);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        tweener?.Kill();
        tweener = null;
    }

    public async UniTask Open()
    {
        OnPreEnter();
        var t = tweener = CachedRectTr.DOAnchorPosY(0, openDuration).SetEase(Ease.OutSine);
        // await UniTask.WaitUntil(() => !t.active);
        while (t.active)
        {
            await UniTask.Yield();
        }
        tweener = null;
        OnPostEnter();
    }

    public async UniTask Close()
    {
        OnPreExit();
        tweener?.Kill();
        var height = CachedRectTr.rect.height;
        var t = tweener = CachedRectTr.DOAnchorPosY(-height, closeDuration).SetEase(Ease.InSine);
        // await UniTask.WaitUntil(() => !t.active);
        while (t.active)
        {
            await UniTask.Yield();
        }
        tweener = null;
        OnPostExit();
    }


    public async UniTask ForceClose()
    {
        OnPreExit();
        tweener?.Kill(true);
        var height = CachedRectTr.rect.height;
        var t = tweener = CachedRectTr.DOAnchorPosY(-height, 0).SetEase(Ease.InSine);
        // await UniTask.WaitUntil(() => !t.active);
        while (t.active)
        {
            await UniTask.Yield();
        }
        tweener = null;
        OnPostExit();
    }

    private void Update()
    {
        if (!IngameMainFlowManager.Instance.IsPaused)
            return;
        tweener?.ManualUpdate(Time.deltaTime, Time.deltaTime);
    }

    /// <summary>
    /// 뜨기전
    /// </summary>
    public virtual void OnPreEnter() { }

    /// <summary>
    /// 완전히 뜨고난 뒤
    /// </summary>
    public virtual void OnPostEnter() { }

    /// <summary>
    /// 꺼지기 직전
    /// </summary>
    public virtual void OnPreExit() { }

    /// <summary>
    /// 완전히 안보이게 되었을 때
    /// </summary>
    public virtual void OnPostExit() { }

}

public enum MainPanelType
{
    Training,
    Hero,
    Skill,
}