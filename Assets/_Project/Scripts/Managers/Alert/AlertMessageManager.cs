using RabbitDog;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class AlertMessageManager : SingletonMonoBehaviour<AlertMessageManager>
{
    AlertMessage alertMessage;

    private Transform CachedTr;

    bool isInitialized = false;

    public async Awaitable Initialize()
    {
        if (isInitialized)
            return;

        CachedTr = transform;

        isInitialized = true;

        var handle = Addressables.InstantiateAsync("Prefabs/UI/Popup/Common/PopupToast.prefab", CachedTr);
        var alertGo = await handle.WaitUntilDone();
        alertGo.SetActive(false);
        alertMessage = alertGo.GetComponent<AlertMessage>();
    }

    public void Clear()
    {
        if (!isInitialized)
            return;

        isInitialized = false;

        Addressables.ReleaseInstance(alertMessage.CachedGo);
        Destroy(alertMessage.CachedGo);
    }

    public void ShowAlertMessage(string message)
    {
        ShowAlertMessage(message, Color.white);
    }

    public void ShowAlertMessage(string message, Color color)
    {
        if (SceneUILayerManager.Instance.FloatingNode == null)
            return;

        if (string.IsNullOrWhiteSpace(message))
            return;

        if (alertMessage.Message == message)
            return;

        alertMessage.CachedTr.SetParent(SceneUILayerManager.Instance.FloatingNode, false);
        alertMessage.CachedGo.SetActive(true);
        alertMessage.Show(message, color);
    }

    public void Return(AlertMessage alert)
    {
        alert.CachedGo.SetActive(false);
        alert.CachedTr.SetParent(CachedTr, false);
    }
}
