using RabbitDog;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using WholeMart.UI;

public sealed class LobbyPageHolder : CachedMonoBehaviour
{
    [SerializeField] private Canvas canvas;
    [SerializeField] private LobbyPageBase panel;

    private AsyncOperationHandle handle;
    
    public LobbyPageBase GetPanel()
    {
        if (isLoading)
        {
            return null;
        }

        return panel;
    }

    private bool isEntered;
    private bool isLoading;

    public void OnOutGameExit()
    {
        panel.OnExit();
    }

    public void Initialize(LobbyMainLayer lobbyMain, int index, Vector2 safeAreaSize)
    {
        Vector2 size = CachedRectTr.sizeDelta;
        size.x = safeAreaSize.x;
        CachedRectTr.sizeDelta = size;
        CachedRectTr.anchoredPosition = new Vector2(index * safeAreaSize.x, CachedRectTr.anchoredPosition.y);
        panel.lobbyMain = lobbyMain;
        gameObject.SetActive(false);
    }

    public void OnDrag(Vector2 pos, Vector2 size)
    {
        float width = CachedRectTr.rect.width;
        int rectMinX = Mathf.RoundToInt(CachedRectTr.anchoredPosition.x - (width * 0.5f));
        int rectMaxX = Mathf.RoundToInt(rectMinX + width);
        int viewPortMinX = Mathf.RoundToInt(-pos.x - (size.x * 0.5f));
        int viewPortMaxX = Mathf.RoundToInt(viewPortMinX + size.x);

        if (!isEntered && viewPortMinX < rectMaxX && rectMinX < viewPortMaxX)
        {
            gameObject.SetActive(true);
            isEntered = true;
            panel.OnEnter();
        }

        if (isEntered && (viewPortMaxX <= rectMinX || rectMaxX <= viewPortMinX))
        {
            gameObject.SetActive(false);
            isEntered = false;
            panel.OnExit();
        }
    }

    /// <summary>
    /// 스크린 중앙에 도착하였을 때
    /// </summary>
    public void OnGoTo()
    {
        panel.OnGoTo();
    }
}
