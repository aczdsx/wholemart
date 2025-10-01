#if UNITY_EDITOR
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using JetBrains.Annotations;
using RabbitDog.Utility;
using UnityEngine;
using WholeMart;
using WholeMart.InGame.Prop;
using UnityEditor;
using WholeMart.Common;
using Debug = UnityEngine.Debug;

public class PropIconCaptureSceneController : MonoBehaviour
{
    [SerializeField] private Camera captureCamera;
    [SerializeField] private Transform captureRoot;
    [SerializeField] private PropIconTest test;
    [SerializeField] private BMSlider gauge;
    [SerializeField] private string testPropType = "P1_Alphabet_A_Blue_S";
    
    private RenderTexture renderTexture;

    private PropType[] allPropTypes;

    public PropType[] AllPropTypes
    {
        get
        {
            if (allPropTypes == null)
            {
                var allPropTypes = System.Enum.GetValues(typeof(PropType)) as PropType[];
                var skipList = new List<PropType>
                {
                    PropType.None, PropType.Booster_Rocket, PropType.Booster_Rocket_AD, PropType.Booster_Time,
                };
                this.allPropTypes = System.Array.FindAll(allPropTypes, x => !skipList.Contains(x));
            }
            return allPropTypes;
        }
    }

    bool isReady = false;
    
    private void Start()
    {
        StartAsync().Forget();
    }
    private async Awaitable StartAsync()
    {
        await Awaitable.NextFrameAsync();

        renderTexture = new RenderTexture(128, 128, 24, RenderTextureFormat.ARGB32);
        renderTexture.Create();
        captureCamera.targetTexture = renderTexture;
        // 카메라 설정
        captureCamera.clearFlags = CameraClearFlags.SolidColor; // 배경을 단색으로 설정
        captureCamera.backgroundColor = new Color(0, 0, 0, 0);  // 배경색을 투명으로 설정
        RenderTexture.active = renderTexture;

        Application.runInBackground = true;
        CreateDirectory();
    
        await PropLoader.Instance.LoadProps(AllPropTypes);
        isReady = true;
    }
    
    public void OnClickTest()
    {
        if (!isReady)
            return;
        
        if (System.Enum.TryParse<PropType>(testPropType, out var propType))
        {
            Capture(propType);
            test.SetThumbnailAsync(propType).Forget();
        }
    }
    
    public void OnClickAll()
    {
        if (!isReady)
            return;
        
        CaptureAll().Forget();
    }
    
    private async Awaitable CaptureAll()
    {
        var totalCount = AllPropTypes.Length;
        gauge.SetValue(0, totalCount);
        var currentCount = 0;
        var elapsed = 0;
        foreach (PropType propType in AllPropTypes)
        {
            Capture(propType);
            currentCount++;
            if (elapsed++ > 20)
            {
                elapsed = 0;
                gauge.SetValue(currentCount, totalCount);
                await Awaitable.NextFrameAsync();
            }
        }

        gauge.SetValue(currentCount, totalCount);
        test.SetThumbnailAsync(AllPropTypes[^1]);
    }
    
    private void Capture(PropType propType)
    {
        var prop = PropLoader.Instance.GetPropPrefab(propType);
        if (prop == null)
            return;
        var sprite = CaptureSpriteFromPrefab(prop);
        SaveSpriteToFile(sprite, propType);
    }

    private Sprite CaptureSpriteFromPrefab(GameObject prefab)
    {
        // prefab을 카메라 앞에 배치
        GameObject instance = Instantiate(prefab, captureRoot);
        var prop = instance.GetComponent<PropBase>();
        // 메쉬 스케일 계산
        var instanceMeshRenderers = GetMeshRenderers(instance);

        if (instanceMeshRenderers.Count == 0)
        {
            DestroyImmediate(instance);
            Destroy(renderTexture);
            return null;
        }

        Bounds bounds = new(); // 실제 월드 바운드 가져오기
        foreach (var renderer in instanceMeshRenderers)
        {
            renderer.renderingLayerMask = 1 << 0; // Default layer

            if (bounds.size == Vector3.zero)
                bounds = renderer.bounds;
            else
                bounds.Encapsulate(renderer.bounds);
        }

        Bounds rotatedBounds = new(); // 실제 월드 바운드 가져오기
        var targetRotation = new Vector3(-30f, 0f, 15f);
        if (prop is InGameNormalProp inGameNormalProp)
        {
            targetRotation = inGameNormalProp.TargetRotation;
        }
        else if (prop is InGameChallengeProp inGameChallengeProp)
        {
            targetRotation = inGameChallengeProp.CaptureRotation;
            instance.transform.localScale = inGameChallengeProp.CaptureScale;
        }
        instance.transform.rotation = Quaternion.Euler(targetRotation.x, targetRotation.y, targetRotation.z);
        foreach (var renderer in instanceMeshRenderers)
        {
            renderer.renderingLayerMask = 1 << 0; // Default layer

            if (rotatedBounds.size == Vector3.zero)
                rotatedBounds = renderer.bounds;
            else
                rotatedBounds.Encapsulate(renderer.bounds);
        }

        SetCaptureCamera(bounds, rotatedBounds);

        // 카메라 렌더링
        captureCamera.Render();

        // RenderTexture를 Texture2D로 변환
        RenderTexture.active = renderTexture;
        Texture2D texture = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGBA32, false);
        texture.ReadPixels(new Rect(0, 0, renderTexture.width, renderTexture.height), 0, 0);
        texture.Apply();
        RenderTexture.active = null;

        // 스프라이트 생성
        Sprite capturedSprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));

        DestroyImmediate(instance);

        return capturedSprite; // 캡쳐된 스프라이트 반환
    }

    private void SaveSpriteToFile(Sprite sprite, PropType propType)
    {
        if (sprite == null)
            return;

        Texture2D texture = sprite.texture;
        if (texture == null)
            return;

        byte[] pngData = texture.EncodeToPNG();
        if (pngData == null || pngData.Length == 0)
            return;

        string directoryPath = Path.Combine(Application.dataPath, "_Project", "Textures", "NonAtlas", "PropIcon");
        Directory.CreateDirectory(directoryPath);

        string filePath = Path.Combine(directoryPath, $"{propType}.png");
        File.WriteAllBytes(filePath, pngData);

        string assetPath = GetAssetRelativePath(filePath);
        AssetDatabase.ImportAsset(assetPath);

        var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
            importer.alphaIsTransparency = true;
            SetBoolPropertyIfExists(importer, "spriteGenerateFallbackPhysicsShape", false);
            SetBoolPropertyIfExists(importer, "generateFallbackPhysicsShape", false);
            SetBoolPropertyIfExists(importer, "spriteGeneratePhysicsShape", false);
            SetBoolPropertyIfExists(importer, "generatePhysicsShape", false);

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            SetBoolPropertyIfExists(settings, "spriteGenerateFallbackPhysicsShape", false);
            SetBoolPropertyIfExists(settings, "generateFallbackPhysicsShape", false);
            SetBoolPropertyIfExists(settings, "spriteGeneratePhysicsShape", false);
            SetBoolPropertyIfExists(settings, "generatePhysicsShape", false);
            importer.SetTextureSettings(settings);

            importer.SaveAndReimport();
        }
    }

    private static void SetBoolPropertyIfExists(object target, string propertyName, bool value)
    {
        if (target == null)
            return;

        var property = target.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (property != null && property.PropertyType == typeof(bool) && property.CanWrite)
        {
            property.SetValue(target, value);
        }
        else
        {
            var field = target.GetType().GetField(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (field != null && field.FieldType == typeof(bool))
            {
                field.SetValue(target, value);
            }
        }
    }

    private void CreateDirectory()
    {
        string assetDirectory = "Assets/_Project/Textures/NonAtlas/PropIcon";
        if (!AssetDatabase.IsValidFolder(assetDirectory))
        {
            Directory.CreateDirectory(Path.Combine(Application.dataPath, "_Project", "Textures", "NonAtlas", "PropIcon"));
            AssetDatabase.Refresh();
        }
    }

    private static string GetAssetRelativePath(string absolutePath)
    {
        string assetsDirectory = Application.dataPath;
        if (!absolutePath.StartsWith(assetsDirectory))
            return absolutePath;

        return "Assets" + absolutePath.Substring(assetsDirectory.Length);
    }

    private void SetCaptureCamera(Bounds bounds, Bounds rotatedBounds)
    {
        var extents = Mathf.Max(bounds.extents.x, bounds.extents.y, bounds.extents.z);
        var rotatedEntents = Mathf.Max(rotatedBounds.extents.x, rotatedBounds.extents.y, rotatedBounds.extents.z);
        extents = Mathf.Max(extents, rotatedEntents);

        if (extents < 0.01f)
        {
            Debug.Log($"entents is too small : {extents}");
            extents = 1.5f;
        }

        float distance = extents * 1.25f;
        Vector3 rotatedPos = Quaternion.Euler(60, 0, -15) * new Vector3(0, 0, distance);

        captureCamera.orthographicSize = distance;
        captureCamera.transform.position = bounds.center + Vector3.up * 10;
    }

    public static List<Renderer> GetMeshRenderers(GameObject go)
    {
        var meshRenderers = go.GetComponentsInChildren<MeshRenderer>();
        var skinnedRenderers = go.GetComponentsInChildren<SkinnedMeshRenderer>();

        var renderers = new List<Renderer>();

        foreach (var renderer in meshRenderers)
        {
            renderers.Add(renderer);
        }

        foreach (var renderer in skinnedRenderers)
        {
            renderers.Add(renderer);
        }

        return renderers;
    }
}
#endif
