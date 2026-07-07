#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;

public static class FoodWarsLevelBuilder
{
    const string SCENES_PATH  = "Assets/Scenes";
    const string TOYS_PATH    = "Assets/Prefabs/Toys";

    [MenuItem("FoodWars/Build Level 1 - Habitacion")]
    static void BuildLevel1() => BuildBedroom();

    [MenuItem("FoodWars/Build Level 2 - Mar")]
    static void BuildLevel2() => BuildSeaPlatform();

    [MenuItem("FoodWars/Build Level 3 - Jardin")]
    static void BuildLevel3() => BuildGarden();

    [MenuItem("FoodWars/Setup Level Selector")]
    static void SetupLevelSelector()
    {
        const string selectorPath = "Assets/Scenes/LevelSelector.unity";
        EditorSceneManager.OpenScene(selectorPath);

        var manager = Object.FindFirstObjectByType<LevelSelectorManager>();
        if (manager == null)
        {
            Debug.LogError("LevelSelectorManager no encontrado en la escena.");
            return;
        }

        manager.allLevels = new LevelSelectorManager.LevelData[]
        {
            new LevelSelectorManager.LevelData { levelName = "Habitación",  sceneName = "Level1_Habitacion" },
            new LevelSelectorManager.LevelData { levelName = "El Mar",      sceneName = "Level2_MarPlatform" },
            new LevelSelectorManager.LevelData { levelName = "El Jardín",   sceneName = "Level3_Jardin" },
        };

        EditorUtility.SetDirty(manager);
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        Debug.Log("✓ LevelSelector configurado con 3 niveles.");
    }

    static void BuildBedroom()
    {
        NewScene("Level1_Habitacion");
        AddLighting(new Color(1f, 0.9f, 0.75f));
        AddCamera(new Vector3(0, 30, -38), 42f);

        RenderSettings.ambientLight = new Color(0.6f, 0.55f, 0.5f);

        MakeCube("Suelo", new Vector3(0, 0, 0), new Vector3(44, 0.8f, 32),
            new Color(0.72f, 0.52f, 0.3f));

        var wallBack = MakeCube("Pared_Fondo", new Vector3(0, 9f, 16.5f), new Vector3(44, 18, 1f),
            new Color(0.95f, 0.88f, 0.75f));
        wallBack.GetComponent<Collider>().enabled = false;

        var wallL = MakeCube("Pared_Izq", new Vector3(-22.5f, 9f, 0), new Vector3(1f, 18, 32),
            new Color(0.95f, 0.88f, 0.75f));
        wallL.GetComponent<Collider>().enabled = false;

        var wallR = MakeCube("Pared_Der", new Vector3( 22.5f, 9f, 0), new Vector3(1f, 18, 32),
            new Color(0.95f, 0.88f, 0.75f));
        wallR.GetComponent<Collider>().enabled = false;

        MakeCube("Cama",          new Vector3(-13, 1.5f,  4),  new Vector3(9f, 2f, 14f),   new Color(0.6f, 0.4f, 0.8f));
        MakeCube("Cabecera",      new Vector3(-13, 4f,  10.5f),new Vector3(9f, 5f,  0.8f), new Color(0.5f, 0.3f, 0.7f));
        MakeCube("Almohada",      new Vector3(-13, 2.6f,  8f), new Vector3(5f, 0.7f, 3.5f),Color.white);

        MakeCube("Estanteria",    new Vector3( 15, 3.5f,  5),  new Vector3(9f, 7f,  2f),   new Color(0.55f, 0.38f, 0.22f));
        MakeCube("Repisa1",       new Vector3( 15, 2f,    4f), new Vector3(8f, 0.4f, 1.6f),new Color(0.6f, 0.42f, 0.25f));
        MakeCube("Repisa2",       new Vector3( 15, 4.5f,  4f), new Vector3(8f, 0.4f, 1.6f),new Color(0.6f, 0.42f, 0.25f));
        MakeCube("Bloque_R",      new Vector3( 13, 2.7f,  4f), new Vector3(1.4f, 1.4f, 1.4f), Color.red);
        MakeCube("Bloque_B",      new Vector3( 15, 2.7f,  4f), new Vector3(1.4f, 1.4f, 1.4f), Color.blue);
        MakeCube("Bloque_Y",      new Vector3( 17, 2.7f,  4f), new Vector3(1.4f, 1.4f, 1.4f), Color.yellow);

        MakeCube("Mesa_Estudio",  new Vector3( 4, 1.8f, -9),   new Vector3(10f, 2.4f, 6f), new Color(0.65f, 0.45f, 0.25f));
        MakeCube("Silla",         new Vector3(-2, 1.6f, -9),   new Vector3(4f,  2f,   4f), new Color(0.3f, 0.5f, 0.3f));
        MakeCube("Monitor",       new Vector3( 4, 4f,   -7.5f),new Vector3(5f,  3f,   0.4f),Color.black);

        MakeCube("CajaJuguetes",  new Vector3(-6, 1.4f, -7),   new Vector3(4f, 2.8f, 4f),  new Color(0.2f, 0.5f, 0.9f));
        MakeCylinder("PelotaA",   new Vector3( 9, 1.8f, -3),   new Vector3(2f, 2f, 2f),    new Color(1f, 0.3f, 0.3f));
        MakeCylinder("PelotaB",   new Vector3(-2, 1.8f,  3),   new Vector3(1.8f,1.8f,1.8f),new Color(0.2f, 0.8f, 0.2f));
        MakeCylinder("PelotaC",   new Vector3( 6, 1.8f,  8),   new Vector3(1.6f,1.6f,1.6f),new Color(1f, 0.85f, 0.1f));
        MakeCube("TrenA",         new Vector3(-9, 1.2f,  1),   new Vector3(3f, 1.5f, 2f),  new Color(1f, 0.4f, 0.1f));
        MakeCube("TrenB",         new Vector3(-6, 1.2f,  1),   new Vector3(2.5f,1.2f,1.8f),new Color(0.9f,0.3f,0.1f));

        MakeEliminationZone(new Vector3(0, -6, 0), new Vector3(120, 1, 120));

        var p1 = MakeEmpty("P1SpawPoint", new Vector3(-7, 2f, -2));
        var p2 = MakeEmpty("P2SpawPoint", new Vector3( 7, 2f,  -2));

        var rollerGo = new GameObject("RollingObjectSpawner");
        rollerGo.transform.position = Vector3.zero;
        var roller = rollerGo.AddComponent<RollingObjectSpawner>();
        roller.spawnInterval  = 3.5f;
        roller.initialDelay   = 4f;
        roller.objectsPerWave = 2;
        roller.spawnHeight    = 14f;
        roller.areaHalfX      = 18f;
        roller.areaHalfZ      = 12f;

        AddWeaponSpawners(new Vector3[]
        {
            new Vector3(-8, 1.5f,  5),
            new Vector3( 8, 1.5f,  5),
            new Vector3( 0, 1.5f, -6),
            new Vector3(-8, 1.5f, -5),
        });

        AddManagers(p1.transform, p2.transform);
        SaveScene("Level1_Habitacion");
    }

    static void BuildSeaPlatform()
    {
        NewScene("Level2_MarPlatform");
        AddLighting(new Color(0.85f, 0.95f, 1f));
        AddCamera(new Vector3(0, 30, -40), 42f);

        RenderSettings.ambientLight = new Color(0.4f, 0.6f, 0.75f);
        RenderSettings.fogColor     = new Color(0.5f, 0.75f, 0.9f);
        RenderSettings.fog          = true;
        RenderSettings.fogMode      = FogMode.Linear;
        RenderSettings.fogStartDistance = 60f;
        RenderSettings.fogEndDistance   = 120f;

        var sea = MakeCube("Mar", new Vector3(0, -2f, 0), new Vector3(400, 1, 400),
            new Color(0.1f, 0.4f, 0.75f));
        sea.GetComponent<Collider>().enabled = false;

        var platform = MakeCube("Plataforma", Vector3.zero, new Vector3(30, 0.8f, 22),
            new Color(0.6f, 0.45f, 0.28f));

        var rb              = platform.AddComponent<Rigidbody>();
        rb.mass             = 12f;
        rb.linearDamping    = 2f;
        rb.angularDamping   = 6f;
        rb.constraints      = RigidbodyConstraints.FreezePositionX
                            | RigidbodyConstraints.FreezePositionY
                            | RigidbodyConstraints.FreezePositionZ
                            | RigidbodyConstraints.FreezeRotationY;

        platform.AddComponent<WavePlatform>();

        MakeCube("Barandal_L",  new Vector3(-15.5f, 1.5f, 0), new Vector3(0.6f, 3f, 22), new Color(0.5f, 0.36f, 0.22f));
        MakeCube("Barandal_R",  new Vector3( 15.5f, 1.5f, 0), new Vector3(0.6f, 3f, 22), new Color(0.5f, 0.36f, 0.22f));
        MakeCube("Mástil",      new Vector3(0, 8f, 0),         new Vector3(0.8f, 16f, 0.8f), new Color(0.45f, 0.3f, 0.18f));

        MakeCylinder("Barril1", new Vector3(-6, 1.6f,  4), new Vector3(2.2f, 2.5f, 2.2f), new Color(0.4f, 0.25f, 0.1f));
        MakeCylinder("Barril2", new Vector3( 6, 1.6f, -4), new Vector3(2.2f, 2.5f, 2.2f), new Color(0.4f, 0.25f, 0.1f));
        MakeCylinder("Barril3", new Vector3(-6, 1.6f, -4), new Vector3(2f,   2.2f, 2f),   new Color(0.45f, 0.28f, 0.12f));
        MakeCube("Caja1",       new Vector3(-8, 1.7f, -3), new Vector3(3.5f, 3.5f, 3.5f), new Color(0.55f, 0.4f, 0.25f));
        MakeCube("Caja2",       new Vector3( 8, 1.7f,  3), new Vector3(3.5f, 3.5f, 3.5f), new Color(0.55f, 0.4f, 0.25f));
        MakeCube("Caja3",       new Vector3( 0, 1.7f,  6), new Vector3(3f,   3f,   3f),   new Color(0.5f, 0.38f, 0.23f));

        MakeEliminationZone(new Vector3(0, -6f, 0), new Vector3(400, 1, 400));

        var p1 = MakeEmpty("P1SpawPoint", new Vector3(-7, 1.5f, 0));
        var p2 = MakeEmpty("P2SpawPoint", new Vector3( 7, 1.5f, 0));

        AddWeaponSpawners(new Vector3[]
        {
            new Vector3(-10, 1.5f,  6),
            new Vector3( 10, 1.5f,  6),
            new Vector3(-10, 1.5f, -6),
            new Vector3( 10, 1.5f, -6),
        });

        AddManagers(p1.transform, p2.transform);
        SaveScene("Level2_MarPlatform");
    }

    static void BuildGarden()
    {
        NewScene("Level3_Jardin");
        AddLighting(new Color(1f, 0.98f, 0.85f));
        AddCamera(new Vector3(0, 32, -42), 42f);

        RenderSettings.ambientLight   = new Color(0.55f, 0.65f, 0.4f);
        RenderSettings.fogColor       = new Color(0.7f, 0.85f, 0.6f);
        RenderSettings.fog            = true;
        RenderSettings.fogMode        = FogMode.Linear;
        RenderSettings.fogStartDistance = 70f;
        RenderSettings.fogEndDistance   = 140f;

        var sky = MakeCube("Fondo_Cielo", new Vector3(0, 12f, 60f), new Vector3(160, 50, 1),
            new Color(0.55f, 0.8f, 0.98f));
        sky.GetComponent<Collider>().enabled = false;

        var ground = MakeCube("CespedPrincipal", new Vector3(0, 0, 0), new Vector3(40, 0.8f, 28),
            new Color(0.28f, 0.65f, 0.22f));

        var zone1 = MakeCube("ZonaResbaladiza_1", new Vector3(-10, 0.41f, 0), new Vector3(10, 0.02f, 28),
            new Color(0.28f, 0.65f, 0.22f));
        var sz1 = zone1.AddComponent<SlipperyZone>();
        sz1.dryDuration  = 7f;
        sz1.wetDuration  = 4f;
        sz1.initialDelay = 3f;

        var zone2 = MakeCube("ZonaResbaladiza_2", new Vector3( 10, 0.41f, 0), new Vector3(10, 0.02f, 28),
            new Color(0.28f, 0.65f, 0.22f));
        var sz2 = zone2.AddComponent<SlipperyZone>();
        sz2.dryDuration  = 7f;
        sz2.wetDuration  = 4f;
        sz2.initialDelay = 6f;

        MakeCylinder("Maceta1",  new Vector3(-10, 2f,   8), new Vector3(2.5f, 3f, 2.5f),   new Color(0.7f, 0.4f, 0.2f));
        MakeCylinder("Maceta2",  new Vector3( 10, 2f,  -8), new Vector3(2.5f, 3f, 2.5f),   new Color(0.7f, 0.4f, 0.2f));
        MakeCylinder("Maceta3",  new Vector3(-10, 2f,  -8), new Vector3(2.2f, 2.5f, 2.2f), new Color(0.65f, 0.35f, 0.18f));
        MakeCylinder("Maceta4",  new Vector3( 10, 2f,   8), new Vector3(2.2f, 2.5f, 2.2f), new Color(0.68f, 0.38f, 0.2f));

        MakeSphere("Planta1", new Vector3(-10, 5f,   8), new Vector3(3.5f, 3.5f, 3.5f), new Color(0.2f, 0.55f, 0.15f));
        MakeSphere("Planta2", new Vector3( 10, 5f,  -8), new Vector3(3.5f, 3.5f, 3.5f), new Color(0.25f, 0.6f, 0.18f));
        MakeSphere("Planta3", new Vector3(-10, 4.5f, -8), new Vector3(3f, 3f, 3f),       new Color(0.22f, 0.5f, 0.14f));
        MakeSphere("Planta4", new Vector3( 10, 4.5f,  8), new Vector3(3f, 3f, 3f),       new Color(0.28f, 0.62f, 0.2f));

        MakeCube("Regadera_Cuerpo", new Vector3(15, 4f, 0),   new Vector3(2.5f, 3.5f, 5f),  new Color(0.3f, 0.6f, 0.9f));
        MakeCube("Regadera_Caño",   new Vector3(11, 3.6f, 0), new Vector3(5f,   0.7f, 0.7f), new Color(0.25f, 0.5f, 0.8f));
        MakeCube("Regadera_Asa",    new Vector3(15, 6f, 0),   new Vector3(0.5f, 2.5f, 0.5f), new Color(0.3f, 0.6f, 0.9f));

        for (int i = -9; i <= 9; i++)
        {
            MakeCube($"Cerca_N{i+9}", new Vector3(i * 2f, 1.8f,  14.5f), new Vector3(0.6f, 3f, 0.6f),
                new Color(0.6f, 0.45f, 0.28f));
            MakeCube($"Cerca_S{i+9}", new Vector3(i * 2f, 1.8f, -14.5f), new Vector3(0.6f, 3f, 0.6f),
                new Color(0.6f, 0.45f, 0.28f));
        }

        MakeEliminationZone(new Vector3(0, -6f, 0), new Vector3(120, 1, 120));

        var p1 = MakeEmpty("P1SpawPoint", new Vector3(-7, 1.5f, 0));
        var p2 = MakeEmpty("P2SpawPoint", new Vector3( 7, 1.5f, 0));

        AddWeaponSpawners(new Vector3[]
        {
            new Vector3(-14, 1.5f,  0),
            new Vector3( 14, 1.5f,  0),
            new Vector3(  0, 1.5f,  9),
            new Vector3(  0, 1.5f, -9),
        });

        AddManagers(p1.transform, p2.transform);
        SaveScene("Level3_Jardin");
    }

    static GameObject MakeCube(string name, Vector3 pos, Vector3 scale, Color color)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position   = pos;
        go.transform.localScale = scale;
        ApplyColor(go, color);
        return go;
    }

    static GameObject MakeCylinder(string name, Vector3 pos, Vector3 scale, Color color)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        go.transform.position   = pos;
        go.transform.localScale = scale;
        ApplyColor(go, color);
        return go;
    }

    static GameObject MakeSphere(string name, Vector3 pos, Vector3 scale, Color color)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = name;
        go.transform.position   = pos;
        go.transform.localScale = scale;
        ApplyColor(go, color);
        return go;
    }

    static GameObject MakeEliminationZone(Vector3 pos, Vector3 scale)
    {
        var go = new GameObject("ZonaEliminacion");
        go.transform.position   = pos;
        go.transform.localScale = scale;
        var col = go.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size      = Vector3.one;
        go.AddComponent<LavaDamage>();
        return go;
    }

    static GameObject MakeLava(Vector3 pos, Vector3 scale)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "ZonaEliminacion";
        go.transform.position   = pos;
        go.transform.localScale = scale;
        ApplyColor(go, new Color(1f, 0.25f, 0f));
        go.GetComponent<BoxCollider>().isTrigger = true;
        go.AddComponent<LavaDamage>();
        return go;
    }

    static GameObject MakeEmpty(string name, Vector3 pos)
    {
        var go = new GameObject(name);
        go.transform.position = pos;
        return go;
    }

    static void ApplyColor(GameObject go, Color color)
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit")
                  ?? Shader.Find("Standard");
        if (shader == null) return;
        var mat = new Material(shader) { color = color };
        go.GetComponent<Renderer>().sharedMaterial = mat;
    }

    static void NewScene(string name)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
    }

    static void AddLighting(Color color)
    {
        var go = new GameObject("Directional Light");
        var l  = go.AddComponent<Light>();
        l.type      = LightType.Directional;
        l.intensity = 1.3f;
        l.color     = color;
        l.shadows   = LightShadows.Soft;
        go.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
    }

    static void AddCamera(Vector3 pos, float fov)
    {
        var go  = new GameObject("Main Camera");
        go.tag  = "MainCamera";
        var cam = go.AddComponent<Camera>();
        go.AddComponent<AudioListener>();
        cam.fieldOfView = fov;
        cam.clearFlags  = CameraClearFlags.SolidColor;
        go.transform.position = pos;
        go.transform.rotation = Quaternion.Euler(38f, 0f, 0f);
    }

    static void AddManagers(Transform p1Spawn, Transform p2Spawn)
    {
        var esGo = new GameObject("EventSystem");
        esGo.AddComponent<EventSystem>();
        esGo.AddComponent<StandaloneInputModule>();

        new GameObject("GameManager").AddComponent<GameManager>();

        var spawnerGo = new GameObject("SpawnerManager");
        var spawner   = spawnerGo.AddComponent<CharacterSpawner>();
        spawner.p1StartPoint = p1Spawn;
        spawner.p2StartPoint = p2Spawn;

        var guids   = AssetDatabase.FindAssets("t:Prefab", new[] { TOYS_PATH });
        var prefabs = new List<GameObject>();
        foreach (var guid in guids)
        {
            var path   = AssetDatabase.GUIDToAssetPath(guid);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab != null) prefabs.Add(prefab);
        }
        spawner.characterPrefabs = prefabs.ToArray();
    }

    static void AddWeaponSpawners(Vector3[] positions)
    {
        for (int i = 0; i < positions.Length; i++)
        {
            var go = new GameObject($"WeaponSpawner_{i + 1}");
            go.transform.position = positions[i];
            go.AddComponent<WeaponSpawner>();
        }
    }

    static void AddChaosManager(Transform[] blockSpawns)
    {
        var blockPrefab = FindOrCreateLethalBlock();
        var go    = new GameObject("ChaosManager");
        var chaos = go.AddComponent<ChaosEventManager>();
        if (blockPrefab != null) chaos.blockPrefab = blockPrefab;
    }

    static GameObject FindOrCreateLethalBlock()
    {
        var guids = AssetDatabase.FindAssets("t:Prefab LethalBlock");
        if (guids.Length == 0) guids = AssetDatabase.FindAssets("t:Prefab Block");
        if (guids.Length > 0)
            return AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guids[0]));

        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "LethalBlock";
        go.transform.localScale = new Vector3(2, 2, 2);
        ApplyColor(go, new Color(0.3f, 0.15f, 0.05f));
        var rb = go.AddComponent<Rigidbody>();
        rb.mass = 3f;
        go.AddComponent<LethalBlock>();
        go.AddComponent<TimedDestroy>();

        var prefabPath = "Assets/Prefabs/LethalBlock.prefab";
        var prefab     = PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
        Object.DestroyImmediate(go);
        AssetDatabase.Refresh();
        return prefab;
    }

    static void SaveScene(string fileName)
    {
        var path = $"{SCENES_PATH}/{fileName}.unity";
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), path);
        AssetDatabase.Refresh();

        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if (!scenes.Exists(s => s.path == path))
        {
            scenes.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        Debug.Log($"✓ Escena guardada: {path}");
    }
}
#endif
