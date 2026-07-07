using UnityEditor;
using UnityEngine;

public static class InspectBones
{
    [MenuItem("FoodWars/Inspect Ninja Prefab Structure")]
    public static void InspectPrefab()
    {
        string path = "Assets/Prefabs/Toys/Ninja.prefab";
        GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (go == null) { Debug.LogError("Prefab no encontrado"); return; }

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("=== Ninja Prefab ===");
        PrintHierarchy(go.transform, sb, 0);
        Debug.Log(sb.ToString());
    }

    static void PrintHierarchy(Transform t, System.Text.StringBuilder sb, int depth)
    {
        string indent = new string(' ', depth * 2);
        var comps = t.GetComponents<Component>();
        var compNames = System.Array.ConvertAll(comps, c => c != null ? c.GetType().Name : "null");
        sb.AppendLine($"{indent}{t.name}  [{string.Join(", ", compNames)}]");
        foreach (Transform child in t)
            PrintHierarchy(child, sb, depth + 1);
    }
}
