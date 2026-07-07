#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class CreateWeaponPrefabs
{
    private const string ModelBase  = "Assets/Assets/Armas/Assets Blender-20260528T002731Z-3-001/Assets Blender/Armas/UV/";
    private const string OutputPath = "Assets/Resources/Prefabs/Weapons/";

    private struct WeaponDef
    {
        public string  modelName;
        public bool    isRanged;

        public float damage;
        public float attackRange;
        public float knockbackForce;
        public float cooldown;

        public float  projectileSpeed;
        public float  pushForce;
        public float  splashRadius;
        public bool   useGravity;

        public float   visualScale;
        public Vector3 handPos;
        public Vector3 handRot;
        public Vector3 handScale;
    }

    private static readonly WeaponDef[] Weapons =
    {
        new WeaponDef {
            modelName = "Hacha",      isRanged = false,
            damage = 30f, attackRange = 2.2f, knockbackForce = 12f, cooldown = 0.6f,
            visualScale = 0.25f,
            handPos = new Vector3(0.3f, 0f, 0.5f), handRot = Vector3.zero,
            handScale = Vector3.one
        },
        new WeaponDef {
            modelName = "Hammer",     isRanged = false,
            damage = 40f, attackRange = 2.0f, knockbackForce = 18f, cooldown = 0.9f,
            visualScale = 0.25f,
            handPos = new Vector3(0.3f, 0f, 0.5f), handRot = Vector3.zero,
            handScale = Vector3.one
        },
        new WeaponDef {
            modelName = "punchgun",   isRanged = false,
            damage = 15f, attackRange = 1.8f, knockbackForce = 8f,  cooldown = 0.3f,
            visualScale = 0.22f,
            handPos = new Vector3(0.4f, 0f, 0.4f), handRot = Vector3.zero,
            handScale = Vector3.one
        },
        new WeaponDef {
            modelName = "RaquetaElectrica", isRanged = false,
            damage = 25f, attackRange = 2.8f, knockbackForce = 14f, cooldown = 0.5f,
            visualScale = 0.28f,
            handPos = new Vector3(0.3f, 0f, 0.6f), handRot = Vector3.zero,
            handScale = Vector3.one
        },
        new WeaponDef {
            modelName = "Sword",      isRanged = false,
            damage = 22f, attackRange = 3.0f, knockbackForce = 10f, cooldown = 0.45f,
            visualScale = 0.25f,
            handPos = new Vector3(0.3f, 0f, 0.5f), handRot = Vector3.zero,
            handScale = Vector3.one
        },
        new WeaponDef {
            modelName = "Bazuca",     isRanged = true,
            damage = 50f, cooldown = 1.2f,
            projectileSpeed = 18f, pushForce = 20f,
            splashRadius = 3f, useGravity = true,
            visualScale = 0.2f,
            handPos = new Vector3(0.4f, 0.1f, 0.7f), handRot = Vector3.zero,
            handScale = Vector3.one
        },
        new WeaponDef {
            modelName = "Firegun",    isRanged = true,
            damage = 20f, cooldown = 0.35f,
            projectileSpeed = 30f, pushForce = 10f,
            splashRadius = 0f, useGravity = false,
            visualScale = 0.22f,
            handPos = new Vector3(0.4f, 0f, 0.6f), handRot = Vector3.zero,
            handScale = Vector3.one
        },
        new WeaponDef {
            modelName = "Pistola",    isRanged = true,
            damage = 25f, cooldown = 0.4f,
            projectileSpeed = 25f, pushForce = 12f,
            splashRadius = 0f, useGravity = false,
            visualScale = 0.2f,
            handPos = new Vector3(0.4f, 0f, 0.5f), handRot = Vector3.zero,
            handScale = Vector3.one
        },
    };

    [MenuItem("FoodWars/Crear Prefabs de Armas (3D)")]
    public static void CreateAll()
    {

        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");
        if (!AssetDatabase.IsValidFolder("Assets/Resources/Prefabs"))
            AssetDatabase.CreateFolder("Assets/Resources", "Prefabs");
        if (!AssetDatabase.IsValidFolder("Assets/Resources/Prefabs/Weapons"))
            AssetDatabase.CreateFolder("Assets/Resources/Prefabs", "Weapons");

        int created = 0;

        foreach (var def in Weapons)
        {
            string modelPath = ModelBase + def.modelName + ".blend";
            string outPath   = OutputPath + def.modelName + ".prefab";

            GameObject modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            if (modelAsset == null)
            {
                Debug.LogWarning($"[WeaponPrefabs] Modelo no encontrado: {modelPath}");
                continue;
            }

            var root = new GameObject(def.modelName);
            root.tag = "Weapon";

            var visual = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset);
            visual.name = def.modelName + "_Visual";
            visual.transform.SetParent(root.transform, false);
            visual.transform.localScale = Vector3.one * def.visualScale;
            PrefabUtility.UnpackPrefabInstance(visual,
                PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);

            foreach (var cam in root.GetComponentsInChildren<Camera>(true))
                Object.DestroyImmediate(cam.gameObject);
            foreach (var light in root.GetComponentsInChildren<Light>(true))
                Object.DestroyImmediate(light.gameObject);
            foreach (var mc in root.GetComponentsInChildren<MeshCollider>(true))
                Object.DestroyImmediate(mc);

            var renderers = root.GetComponentsInChildren<Renderer>(true);
            Vector3 boxCenter = new Vector3(0, 0.5f, 0);
            Vector3 boxSize   = new Vector3(2f, 2f, 2f);
            if (renderers.Length > 0)
            {
                Bounds bounds = renderers[0].bounds;
                foreach (var r in renderers) bounds.Encapsulate(r.bounds);
                boxCenter = root.transform.InverseTransformPoint(bounds.center);
                boxSize   = bounds.size + Vector3.one * 1.5f;
            }

            var box = root.AddComponent<BoxCollider>();
            box.center    = boxCenter;
            box.size      = boxSize;
            box.isTrigger = true;

            var rb = root.AddComponent<Rigidbody>();
            rb.mass        = 0.7f;
            rb.isKinematic = true;

            if (!def.isRanged)
            {
                var mw = root.AddComponent<MeleeWeapon>();
                mw.weaponName     = def.modelName;
                mw.damage         = def.damage;
                mw.attackRange    = def.attackRange;
                mw.knockbackForce = def.knockbackForce;
                mw.cooldown       = def.cooldown;
                mw.handLocalPosition = def.handPos;
                mw.handLocalRotation = def.handRot;
                mw.handLocalScale    = def.handScale;
            }
            else
            {
                var rw = root.AddComponent<RangedWeapon>();
                rw.weaponName         = def.modelName;
                rw.projectileDamage   = def.damage;
                rw.cooldown           = def.cooldown;
                rw.projectileSpeed    = def.projectileSpeed;
                rw.pushForce          = def.pushForce;
                rw.splashRadius       = def.splashRadius;
                rw.useGravity         = def.useGravity;
                rw.handLocalPosition  = def.handPos;
                rw.handLocalRotation  = def.handRot;
                rw.handLocalScale     = def.handScale;
            }

            bool success;
            PrefabUtility.SaveAsPrefabAsset(root, outPath, out success);
            Object.DestroyImmediate(root);

            if (success)
            {
                created++;
                Debug.Log($"[WeaponPrefabs] Creado: {outPath}");
            }
            else
            {
                Debug.LogError($"[WeaponPrefabs] Error al guardar: {outPath}");
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"[WeaponPrefabs] ¡Listo! {created}/{Weapons.Length} prefabs creados en {OutputPath}");
    }
}
#endif
