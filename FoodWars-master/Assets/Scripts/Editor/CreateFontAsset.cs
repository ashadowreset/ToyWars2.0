#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore;
using UnityEngine.TextCore.LowLevel;

public static class CreateFontAsset
{
    private const string FontPath      = "Assets/Font/Crayonified Demo.ttf";
    private const string OutputPath    = "Assets/Font/Crayonified Demo SDF.asset";

    [MenuItem("FoodWars/Crear TMP Font Asset (Crayonified)")]
    public static void Create()
    {
        Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (font == null)
        {
            Debug.LogError($"[FontAsset] No se encontró la font en: {FontPath}");
            EditorUtility.DisplayDialog("Error", $"No se encontró:\n{FontPath}", "OK");
            return;
        }

        TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(
            font,
            samplingPointSize:  90,
            atlasPadding:       9,
            renderMode:              GlyphRenderMode.SDFAA,
            atlasWidth:              1024,
            atlasHeight:             1024,
            atlasPopulationMode:     AtlasPopulationMode.Dynamic,
            enableMultiAtlasSupport: true
        );

        if (fontAsset == null)
        {
            Debug.LogError("[FontAsset] TMP_FontAsset.CreateFontAsset devolvió null.");
            return;
        }

        fontAsset.name = "Crayonified Demo SDF";

        AssetDatabase.CreateAsset(fontAsset, OutputPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"[FontAsset] Font creada: {OutputPath}");
        EditorUtility.DisplayDialog("FoodWars – Font",
            $"¡Listo!\nFont guardada en:\n{OutputPath}\n\nAsignala en cualquier TextMeshPro como Font Asset.", "OK");

        Selection.activeObject = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(OutputPath);
    }
}
#endif
