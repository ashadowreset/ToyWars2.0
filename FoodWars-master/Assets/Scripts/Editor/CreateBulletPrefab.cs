using UnityEngine;
using UnityEditor;

public static class CreateBulletPrefab
{
    [MenuItem("FoodWars/Create Bullet Prefab")]
    public static void Create()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
            AssetDatabase.CreateFolder("Assets", "Prefabs");

        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "WaterBullet";
        go.transform.localScale = Vector3.one * 0.4f;

        var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        if (shader != null)
        {
            var mat = new Material(shader) { color = new Color(0f, 0.5f, 1f) };
            AssetDatabase.CreateAsset(mat, "Assets/Prefabs/WaterBullet_Mat.mat");
            go.GetComponent<Renderer>().sharedMaterial = mat;
        }

        var rb = go.GetComponent<Rigidbody>();
        if (rb == null) rb = go.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        var col = go.GetComponent<SphereCollider>();
        if (col == null) col = go.AddComponent<SphereCollider>();
        col.isTrigger = false;
        col.radius = 0.5f;

        var proj = go.AddComponent<Projectile>();
        proj.speed     = 25f;
        proj.pushForce = 12f;
        proj.damage    = 20f;
        proj.lifetime  = 4f;

        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");
        if (!AssetDatabase.IsValidFolder("Assets/Resources/Prefabs"))
            AssetDatabase.CreateFolder("Assets/Resources", "Prefabs");

        string path = "Assets/Resources/Prefabs/WaterBullet.prefab";
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"[FoodWars] Prefab creado en {path}");
        EditorUtility.FocusProjectWindow();
        Selection.activeObject = prefab;
    }
}
