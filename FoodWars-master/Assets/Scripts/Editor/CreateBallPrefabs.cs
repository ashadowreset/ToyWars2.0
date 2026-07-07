#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class CreateBallPrefabs
{
    private const string BlendPath  = "Assets/Models/Pelotas.blend";
    private const string OutputPath = "Assets/Resources/Prefabs/Balls/";

    private static readonly string[] BallNames =
        { "Pelota_Futbol", "Pelota_Playa", "Pelota_Voley" };

    [MenuItem("FoodWars/Crear Prefabs de Pelotas")]
    public static void CreateAll()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");
        if (!AssetDatabase.IsValidFolder("Assets/Resources/Prefabs"))
            AssetDatabase.CreateFolder("Assets/Resources", "Prefabs");
        if (!AssetDatabase.IsValidFolder("Assets/Resources/Prefabs/Balls"))
            AssetDatabase.CreateFolder("Assets/Resources/Prefabs", "Balls");

        int created = 0;

        foreach (string ballName in BallNames)
        {
            string outPath = OutputPath + ballName + ".prefab";

            GameObject modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(BlendPath);
            if (modelAsset == null)
            {
                Debug.LogWarning($"[BallPrefabs] No se encontró {BlendPath}");
                continue;
            }

            var root = new GameObject(ballName);
            root.transform.localScale = Vector3.one * 2f;

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset);
            PrefabUtility.UnpackPrefabInstance(instance,
                PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);

            foreach (var cam   in instance.GetComponentsInChildren<Camera>(true))
                Object.DestroyImmediate(cam.gameObject);
            foreach (var light in instance.GetComponentsInChildren<Light>(true))
                Object.DestroyImmediate(light.gameObject);
            foreach (var mc    in instance.GetComponentsInChildren<MeshCollider>(true))
                Object.DestroyImmediate(mc);

            GameObject target = FindInChildren(instance.transform, ballName);
            if (target != null)
            {
                target.transform.SetParent(root.transform, false);
                target.transform.localPosition = Vector3.zero;
                target.transform.localRotation = Quaternion.identity;
                target.transform.localScale    = Vector3.one;
            }

            Object.DestroyImmediate(instance);

            var sphere = root.AddComponent<SphereCollider>();
            sphere.radius    = 1f;
            sphere.isTrigger = true;

            var rb         = root.AddComponent<Rigidbody>();
            rb.isKinematic = true;

            root.AddComponent<RollingBall>();

            bool ok;
            PrefabUtility.SaveAsPrefabAsset(root, outPath, out ok);
            Object.DestroyImmediate(root);

            if (ok)
            {
                created++;
                Debug.Log($"[BallPrefabs] Creado: {outPath}");
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"[BallPrefabs] ¡Listo! {created}/{BallNames.Length} prefabs creados en {OutputPath}");
    }

    static GameObject FindInChildren(Transform parent, string name)
    {
        foreach (Transform t in parent.GetComponentsInChildren<Transform>(true))
            if (t.name == name) return t.gameObject;
        return null;
    }
}
#endif
