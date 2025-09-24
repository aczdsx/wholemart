using System;
using System.Collections;
using System.Collections.Generic;
using CookApps.Playgrounds;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

//public class MainPanelHolder : MonoBehaviour {
//    [SerializeField] private Canvas canvas;
//    [SerializeField] private RectTransform rect;
//    [SerializeField] private AssetReference panelRef;
//    [SerializeField] private MainPanelBase panel;
//    public MainPanelBase GetPanel() => panel;

//    public bool HasPanel { get; private set; }

//    public async UniTask Initialize()
//    {
//        canvas.enabled = false;

//        HasPanel = panel != null || panelRef.RuntimeKeyIsValid();
//        if (panel == null && panelRef.RuntimeKeyIsValid())
//        {
//            var go = await AddressableInstantiateHelper.InstantiateAsync(panelRef, rect);
//            await UniTask.NextFrame();
//            gameObject.SetActive(false);
//            panel = go.GetComponent<MainPanelBase>();
//        }
//    }

//    private void OnDestroy()
//    {
//        if (panel != null)
//        {
//            AddressableInstantiateHelper.ReleaseGameObject(panel.gameObject);
//        }
//    }

//    public async UniTask Open()
//    {
//        while (panel == null)
//        {
//            await UniTask.Yield();
//        }

//        canvas.enabled = true;
//        gameObject.SetActive(true);
//        await panel.Open();
//    }

//    public async UniTask Close()
//    {
//        while (panel == null)
//        {
//            await UniTask.Yield();
//        }

//        await panel.Close();
//        canvas.enabled = false;
//        gameObject.SetActive(false);
//    }
//}

public class MainPanelHolder : MonoBehaviour
{
    [SerializeField] private Canvas canvas;
    [SerializeField] private RectTransform rect;
    [SerializeField] private AssetReference panelRef;
    [SerializeField] private double destroyTime = 60;
    private bool isOpen;
    private double destroyAt;
    private MainPanelBase panel;
    public event Action<MainPanelBase> OnPanelLoaded;
    public event Action<MainPanelBase> OnPanelUnloaded;
    private Action<MainPanelBase> onPanelLoadedOneTime;
    private Action<MainPanelBase> onPanelUnloadedOneTime;

    public MainPanelBase GetPanel() => panel;
    public bool HasPanel { get; private set; }
    public bool IsBusy => curState >= STATE_LOGING && curState <= STATE_CLOSING || nextState >= STATE_LOGING && nextState <= STATE_CLOSING;

    const int STATE_LOGING = 1;
    const int STATE_OPENING = 2;
    const int STATE_CLOSING = 3;
    const int STATE_OPEN = 4;
    const int STATE_CLOSED = 5;
    private int nextState;
    private int curState = STATE_CLOSED;
    private class Task
    {
        public UniTaskCompletionSource tcs;
        public bool isOpen;
    }
    private Queue<Task> tasks = new();
    private UniTask openTask;
    private UniTask closeTask;
    private AsyncOperationHandle<GameObject> loadHandle;
    private GraphicRaycaster graphicRaycaster;

    public void Initialize()
    {
        canvas.enabled = false;
        HasPanel = panelRef.RuntimeKeyIsValid();
        if (HasPanel)
        {
            Addressables.DownloadDependenciesAsync(panelRef, true);
        }
        graphicRaycaster = GetComponent<GraphicRaycaster>();
    }

    private void OnDestroy()
    {
        if (panel != null)
        {
            panelRef.ReleaseInstance(panel.CachedGo);
            panel = null;
        }
        graphicRaycaster = null;
    }

    private void Update()
    {
        if (nextState > 0)
        {
            curState = nextState;
            nextState = 0;
            switch (curState)
            {
                case STATE_LOGING:
                {
                    loadHandle = default;
                    if (panel != null)
                    {
                        panel.gameObject.SetActive(true);
                        nextState = STATE_OPENING;
                        break;
                    }
                    loadHandle = panelRef.InstantiateAsync(rect);
                    break;
                }
                case STATE_OPENING:
                {
                    canvas.enabled = true;
                    OnPanelLoaded?.Invoke(panel);
                    onPanelLoadedOneTime?.Invoke(panel);
                    onPanelLoadedOneTime = null;
                    openTask = panel.Open();
                    break;
                }
                case STATE_CLOSING:
                {
                    closeTask = panel.Close();
                    break;
                }
                case STATE_CLOSED:
                {
                    canvas.enabled = false;
                    panel.CachedGo.SetActive(false);
                    if (destroyTime > 0)
                    {
                        destroyAt = Time.realtimeSinceStartupAsDouble + destroyTime;
                    }
                    if (graphicRaycaster != null)
                    {
                        (typeof(GraphicRaycaster).GetField("m_RaycastResults", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(graphicRaycaster) as List<Graphic>)?.Clear();
                    }
                    break;
                }
            }
        }
        switch (curState)
        {
            case STATE_LOGING:
            {
                if (loadHandle.IsValid() && loadHandle.IsDone)
                {
                    var go = loadHandle.Result;
                    panel = go.GetComponent<MainPanelBase>();
                    panel.CachedGo.SetActive(true);
                    loadHandle = default;
                    nextState = STATE_OPENING;
                    break;
                }
                break;
            }
            case STATE_OPENING:
            {
                if (openTask.Status == UniTaskStatus.Succeeded)
                {
                    openTask = default;
                    tasks.Dequeue().tcs.TrySetResult();
                    nextState = STATE_OPEN;
                }
                break;
            }
            case STATE_CLOSING:
            {
                if (closeTask.Status == UniTaskStatus.Succeeded)
                {
                    closeTask = default;
                    tasks.Dequeue().tcs.TrySetResult();
                    nextState = STATE_CLOSED;
                }
                break;
            }
            case STATE_OPEN:
            {
                if (!tasks.TryPeek(out var task))
                {
                    break;
                }
                if (task.isOpen)
                {
                    tasks.Dequeue();
                    task.tcs.TrySetResult();
                    break;
                }
                nextState = STATE_CLOSING;
                break;
            }
            case STATE_CLOSED:
            {
                if (!tasks.TryPeek(out var task))
                {
                    if (destroyAt > 0 && Time.realtimeSinceStartupAsDouble > destroyAt)
                    {
                        destroyAt = 0;
                        if (panel != null)
                        {
                            OnPanelUnloaded?.Invoke(panel);
                            onPanelUnloadedOneTime?.Invoke(panel);
                            onPanelUnloadedOneTime = null;
                            panelRef.ReleaseInstance(panel.CachedGo);
                            Destroy(panel.CachedGo);
                            panel = null;
                        }
                    }
                    break;
                }
                if (!task.isOpen)
                {
                    tasks.Dequeue();
                    task.tcs.TrySetResult();
                    break;
                }
                nextState = STATE_LOGING;
                break;
            }
        }
        //if (!isOpen && destroyAt > 0 && Time.realtimeSinceStartupAsDouble > destroyAt)
        //{
        //    destroyAt = 0;
        //    if (panel != null)
        //    {
        //        OnPanelUnloaded?.Invoke(panel);
        //        onPanelUnloadedOneTime?.Invoke(panel);
        //        onPanelUnloadedOneTime = null;
        //        panelRef.ReleaseInstance(panel.CachedGo);
        //        Destroy(panel.CachedGo);
        //        panel = null;
        //    }
        //}
    }

    public UniTask Open()
    {
        var tcs = new UniTaskCompletionSource();
        tasks.Enqueue(new Task { tcs = tcs, isOpen = true });
        Update();
        return tcs.Task;
        //isOpen = true;
        //destroyAt = 0;
        //if (panel == null)
        //{
        //    var go = await panelRef.InstantiateAsync(rect);
        //    if (!isOpen)
        //    {
        //        panelRef.ReleaseInstance(go);
        //        Destroy(go);
        //        return;
        //    }
        //    if (panel != null)
        //    {
        //        panelRef.ReleaseInstance(panel.CachedGo);
        //        Destroy(panel.CachedGo);
        //    }
        //    panel = go.GetComponent<MainPanelBase>();
        //    panel.CachedGo.SetActive(true);
        //    await UniTask.NextFrame();
        //}
        //else
        //{
        //    panel.gameObject.SetActive(true);
        //}
        //canvas.enabled = true;
        //OnPanelLoaded?.Invoke(panel);
        //onPanelLoadedOneTime?.Invoke(panel);
        //onPanelLoadedOneTime = null;
        //await panel.Open();
    }

    public UniTask Close()
    {
        var tcs = new UniTaskCompletionSource();
        tasks.Enqueue(new Task { tcs = tcs, isOpen = false });
        Update();
        return tcs.Task;
        //isOpen = false;
        //destroyAt = 0;
        //if (panel == null)
        //{
        //    return;
        //}
        //await panel.Close();
        //if (!this)
        //{
        //    return;
        //}
        //canvas.enabled = false;
        //if (panel != null)
        //{
        //    panel.CachedGo.SetActive(false);
        //}

        //destroyAt = Time.realtimeSinceStartupAsDouble + destroyTime;
    }

    public UniTask ForceClose()
    {
        var tcs = new UniTaskCompletionSource();
        tasks.Enqueue(new Task { tcs = tcs, isOpen = false });
        Update();
        return tcs.Task;
        //isOpen = false;
        //destroyAt = 0;
        //if (panel == null)
        //{
        //    return;
        //}
        //await panel.ForceClose();
        //if (!this)
        //{
        //    return;
        //}
        //canvas.enabled = false;
        //if (panel != null)
        //{
        //    panel.gameObject.SetActive(false);
        //}
        //destroyAt = Time.realtimeSinceStartupAsDouble + destroyTime;
    }

    public void SetOnPanelLoadedOneTime(Action<MainPanelBase> action)
    {
        if (isOpen)
        {
            action?.Invoke(panel);
        }
        else
        {
            onPanelLoadedOneTime = action;
        }
    }

    public void SetOnPanelUnloadedOneTime(Action<MainPanelBase> action)
    {
        if (!isOpen)
            return;

        onPanelUnloadedOneTime = action;
    }
}
