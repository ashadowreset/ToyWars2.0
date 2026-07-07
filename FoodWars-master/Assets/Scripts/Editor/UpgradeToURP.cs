using UnityEngine;
using UnityEditor;

public class UpgradeToURP
{
    [MenuItem("FoodWars/Fix Scene Materials to URP")]
    static void FixSceneMaterials()
    {
        var urpShader = Shader.Find("Universal Render Pipeline/Lit");
        if (urpShader == null) { Debug.LogError("[FoodWars] URP shader not found."); return; }

        var renderers = Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        int count = 0;
        foreach (var r in renderers)
        {
            foreach (var mat in r.sharedMaterials)
            {
                if (mat == null) continue;
                if (mat.shader != null && mat.shader.name.StartsWith("Universal Render Pipeline")) continue;

                Color col = mat.HasProperty("_Color")      ? mat.GetColor("_Color")
                          : mat.HasProperty("_BaseColor")  ? mat.GetColor("_BaseColor")
                          : Color.white;

                mat.shader = urpShader;
                mat.SetColor("_BaseColor", col);
                if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0f);
                if (mat.HasProperty("_Metallic"))   mat.SetFloat("_Metallic",   0f);
                EditorUtility.SetDirty(mat);
                count++;
            }
        }
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        Debug.Log($"[FoodWars] {count} materiales de escena convertidos a URP/Lit.");
    }

    [MenuItem("FoodWars/Upgrade LowPoly Materials to URP")]
    static void Upgrade()
    {
        var urpShader = Shader.Find("Universal Render Pipeline/Lit");
        if (urpShader == null)
        {
            Debug.LogError("[FoodWars] URP shader not found.");
            return;
        }

        string[] guids = AssetDatabase.FindAssets("t:Material");
        int count = 0;

        foreach (var guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.ToLower().Contains("lowpoly")) continue;
            if (path.ToLower().Contains("skybox")) continue;

            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) continue;

            string shaderName = mat.shader != null ? mat.shader.name : "";
            if (shaderName.StartsWith("Universal Render Pipeline")) continue;

            Color col = Color.white;
            if      (mat.HasProperty("_Color"))     col = mat.GetColor("_Color");
            else if (mat.HasProperty("_BaseColor")) col = mat.GetColor("_BaseColor");

            mat.shader = urpShader;
            mat.SetColor("_BaseColor", col);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0f);
            if (mat.HasProperty("_Metallic"))   mat.SetFloat("_Metallic",   0f);

            EditorUtility.SetDirty(mat);
            count++;
            Debug.Log($"[URP] Convertido: {path}");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"[FoodWars] {count} materiales LowPoly convertidos a URP/Lit.");
    }
}
