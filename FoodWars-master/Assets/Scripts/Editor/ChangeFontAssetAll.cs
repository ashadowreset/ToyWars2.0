#if UNITY_EDITOR
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ChangeFontAssetAll
{
    private const string FontPath = "Assets/Font/Crayonified Demo SDF.asset";

    [MenuItem("FoodWars/Cambiar Font a Crayonified (Todo el proyecto)")]
    public static void ChangeAll()
    {
        TMP_FontAsset newFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        if (newFont == null)
        {
            EditorUtility.DisplayDialog("Error",
                $"No se encontró el Font Asset en:\n{FontPath}\n\nEjecutá primero: FoodWars → Crear TMP Font Asset (Crayonified)", "OK");
            return;
        }

        int totalChanged = 0;

        string[] sceneGuids = AssetDatabase.FindAssets("t:Scene", new[] { "Assets" });

        string currentScenePath = SceneManager.GetActiveScene().path;

        foreach (string guid in sceneGuids)
        {
            string scenePath = AssetDatabase.GUIDToAssetPath(guid);

            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            int changed = ReplaceInScene(newFont);

            if (changed > 0)
            {
                EditorSceneManager.SaveScene(scene);
                Debug.Log($"[FontChange] {scenePath} → {changed} textos cambiados.");
            }

            totalChanged += changed;
        }

        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" });

        foreach (string guid in prefabGuids)
        {
            string prefabPath = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null) continue;

            var tmps = prefab.GetComponentsInChildren<TMP_Text>(true);
            bool prefabChanged = false;

            foreach (var tmp in tmps)
            {
                if (tmp.font == newFont) continue;
                tmp.font = newFont;
                EditorUtility.SetDirty(tmp);
                prefabChanged = true;
                totalChanged++;
            }

            if (prefabChanged)
            {
                PrefabUtility.SavePrefabAsset(prefab);
                Debug.Log($"[FontChange] Prefab: {prefabPath} → {tmps.Length} textos cambiados.");
            }
        }

        if (!string.IsNullOrEmpty(currentScenePath))
            EditorSceneManager.OpenScene(currentScenePath, OpenSceneMode.Single);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"[FontChange] ¡Listo! Total cambiados: {totalChanged} componentes.");
        EditorUtility.DisplayDialog("FoodWars – Font",
            $"¡Listo!\n{totalChanged} textos cambiados a Crayonified en todo el proyecto.", "OK");
    }

    static int ReplaceInScene(TMP_FontAsset newFont)
    {
        int count = 0;
        var roots = SceneManager.GetActiveScene().GetRootGameObjects();

        foreach (var root in roots)
        {
            var tmps = root.GetComponentsInChildren<TMP_Text>(true);
            foreach (var tmp in tmps)
            {
                if (tmp.font == newFont) continue;
                tmp.font = newFont;
                EditorUtility.SetDirty(tmp);
                count++;
            }
        }
        return count;
    }
}
#endif
