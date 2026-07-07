using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public class CreateSlipperyMaterial
{
    [MenuItem("FoodWars/Apply Slippery Platform Material")]
    public static void TryApply()
    {
        if (!AssetDatabase.IsValidFolder("Assets/PhysicsMaterials"))
            AssetDatabase.CreateFolder("Assets", "PhysicsMaterials");

        string assetPath = "Assets/PhysicsMaterials/SlipperyPlatform.asset";

        var mat = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(assetPath);
        if (mat == null)
        {
            mat = new PhysicsMaterial("SlipperyPlatform");
            AssetDatabase.CreateAsset(mat, assetPath);
        }

        mat.staticFriction  = 0f;
        mat.dynamicFriction = 0f;
        mat.bounciness      = 0f;
        mat.frictionCombine = PhysicsMaterialCombine.Minimum;
        mat.bounceCombine   = PhysicsMaterialCombine.Minimum;
        EditorUtility.SetDirty(mat);
        AssetDatabase.SaveAssets();

        var go = GameObject.Find("Plataforma");
        if (go == null)
        {
            Debug.LogWarning("[FoodWars] 'Plataforma' not found in active scene — open Level2_MarPlatform first.");
            return;
        }

        int count = 0;
        foreach (var col in go.GetComponentsInChildren<Collider>())
        {
            col.material = mat;
            EditorUtility.SetDirty(col);
            count++;
        }

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        AssetDatabase.Refresh();
        Debug.Log($"[FoodWars] SlipperyPlatform applied to {count} collider(s) on Plataforma.");
    }
}
