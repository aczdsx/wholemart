using System.Collections;
using RabbitDog.UIManagements;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class EntrySceneController : MonoBehaviour
{
    #region field - serialized
    [SerializeField] private AssetReferenceT<TMP_FontAsset> fallbackFont;
    [SerializeField] private Sprite dimLayerSprite;
    #endregion

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    IEnumerator Start()
    {
        yield return null;

        TMP_Settings.fallbackFontAssets.Clear();
        var h = fallbackFont.LoadAssetAsync<TMP_FontAsset>();
        yield return h;
        if (h.Result != null)
            TMP_Settings.fallbackFontAssets.Add(h.Result);

        
        SceneUILayerManager.Instance.Initialize(new SceneUILayerDatabaseImpl(dimLayerSprite));
        SceneUILayerManager.Instance.ChangeScene("Splash");
    }
}

[GenerateUILayerDatabase]
public partial class SceneUILayerDatabaseImpl : SceneUILayerDatabase
{
    private Sprite dimLayerSprite;
    public SceneUILayerDatabaseImpl(Sprite dimLayerSprite)
    {
        this.dimLayerSprite = dimLayerSprite;
    }
    public override Sprite GetDimLayerSprite()
    {
        return dimLayerSprite;
    }
}
