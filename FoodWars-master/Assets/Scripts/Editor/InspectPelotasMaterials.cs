#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class FixPelotasMaterials
{
    private const string BlendPath  = "Assets/Models/Pelotas.blend";
    private const string MatFolder  = "Assets/Models/Materials";

    private static readonly Dictionary<string, Color> ColorMap = new()
    {
        { "F_Blanco",       new Color(0.95f, 0.95f, 0.95f) },
        { "F_Negro",        new Color(0.05f, 0.05f, 0.05f) },
        { "P_Amarillo.001", new Color(1.00f, 0.80f, 0.00f) },
        { "P_Azul.001",     new Color(0.10f, 0.30f, 0.90f) },
        { "P_Blanco.001",   new Color(0.95f, 0.95f, 0.95f) },
        { "P_Naranja.001",  new Color(1.00f, 0.40f, 0.00f) },
        { "P_Rojo.001",     new Color(0.85f, 0.08f, 0.08f) },
        { "P_Verde.001",    new Color(0.10f, 0.75f, 0.10f) },
        { "Voley_Blue",     new Color(0.10f, 0.35f, 0.90f) },
        { "Voley_Gold",     new Color(0.95f, 0.72f, 0.08f) },
        { "Voley_White",    new Color(0.95f, 0.95f, 0.95f) },
    };

    [MenuItem("FoodWars/Aplicar Colores Pelotas")]
    public static void Apply()
    {
        if (!AssetDatabase.IsValidFolder(MatFolder))
            AssetDatabase.CreateFolder("Assets/Models", "Materials");

        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null)
        {
            Debug.LogError("[PelotasMat] No se encontró URP Lit shader.");
            return;
        }

        var importer = AssetImporter.GetAtPath(BlendPath) as ModelImporter;
        if (importer == null)
        {
            Debug.LogError($"[PelotasMat] No se encontró el importer de {BlendPath}");
            return;
        }

        int count = 0;

        foreach (var kvp in ColorMap)
        {
            string matName = kvp.Key;
            string matPath = $"{MatFolder}/{matName}.mat";

            Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(urpLit) { name = matName };
                AssetDatabase.CreateAsset(mat, matPath);
            }

            mat.SetColor("_BaseColor", kvp.Value);
            mat.SetFloat("_Smoothness", 0.3f);
            EditorUtility.SetDirty(mat);

            var id = new AssetImporter.SourceAssetIdentifier(typeof(Material), matName);
            importer.AddRemap(id, mat);

            Debug.Log($"[PelotasMat] {matName} → {kvp.Value}");
            count++;
        }

        AssetDatabase.SaveAssets();
        importer.SaveAndReimport();
        AssetDatabase.Refresh();

        Debug.Log($"[PelotasMat] ¡Listo! {count} materiales aplicados.");
        EditorUtility.DisplayDialog("FoodWars – Pelotas",
            $"¡Listo! {count} materiales aplicados a Pelotas.blend.", "OK");
    }
}
#endif
