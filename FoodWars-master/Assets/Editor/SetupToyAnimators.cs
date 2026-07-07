using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class SetupToyAnimators
{
    struct CharConfig
    {
        public string prefabPath;
        public string fbxPath;
        public string idleClip;
        public string walkClip;
        public string runClip;
        public string ctrlPath;
    }

    static readonly CharConfig[] Configs = new CharConfig[]
    {
        Cfg("Ninja",                   "Ninja/Ninja",                               "CharacterArmature|Idle", "CharacterArmature|Walk", "CharacterArmature|Run"),
        Cfg("Panda",                   "Panda/Panda",                               "CharacterArmature|CharacterArmature|CharacterArmature|Idle", "CharacterArmature|CharacterArmature|CharacterArmature|Walk", "CharacterArmature|CharacterArmature|CharacterArmature|Run"),
        Cfg("Demon",                   "Demon/Demon",                               "CharacterArmature|Idle", "CharacterArmature|Walk", "CharacterArmature|Run"),
        Cfg("Fish",                    "Fish/Fish",                                 "CharacterArmature|Idle", "CharacterArmature|Walk", "CharacterArmature|Run"),
        Cfg("Cactoro",                 "Cactoro/Cactoro",                           "CharacterArmature|Idle", "CharacterArmature|Walk", "CharacterArmature|Run"),
        Cfg("BlueDemon",               "Blue Demon/BlueDemon",                      "CharacterArmature|Idle", "CharacterArmature|Walk", "CharacterArmature|Run"),
        Cfg("MushroomKing",            "Mushroom King/MushroomKing",                "CharacterArmature|Idle", "CharacterArmature|Walk", "CharacterArmature|Run"),
        Cfg("Rabbit_Bald",             "Rabbit/Rabbit_Bald",                        "CharacterArmature|CharacterArmature|CharacterArmature|Idle", "CharacterArmature|CharacterArmature|CharacterArmature|Walk", "CharacterArmature|CharacterArmature|CharacterArmature|Run"),
        Cfg("Astronaut_FinnTheFrog",   "Astronaut/Astronaut_FinnTheFrog",           "CharacterArmature|Idle", "CharacterArmature|Walk", "CharacterArmature|Run"),
        Cfg("Astronaut_FernandoTheFlamingo", "Astronaut (1)/Astronaut_FernandoTheFlamingo", "CharacterArmature|Idle", "CharacterArmature|Walk", "CharacterArmature|Run"),
        Cfg("Astronaut_BarbaraTheBee", "Astronaut (2)/Astronaut_BarbaraTheBee",     "CharacterArmature|Idle", "CharacterArmature|Walk", "CharacterArmature|Run"),
        Cfg("Robot (1)",               "Animated Robot/Robot (1)",                  "RobotArmature|Robot_Idle", "RobotArmature|Robot_Walking", "RobotArmature|Robot_Running"),
    };

    static CharConfig Cfg(string name, string fbxRelPath, string idle, string walk, string run)
    {
        return new CharConfig
        {
            prefabPath = $"Assets/Prefabs/Toys/{name}.prefab",
            fbxPath    = $"Assets/Assets/Player Models/{fbxRelPath}.fbx",
            idleClip   = idle,
            walkClip   = walk,
            runClip    = run,
            ctrlPath   = $"Assets/Prefabs/Toys/AnimCtrl_{name}.controller",
        };
    }

    [MenuItem("FoodWars/Setup Toy Animators")]
    public static void Run()
    {
        int ok = 0, fail = 0;

        foreach (var cfg in Configs)
        {
            AnimationClip idle = LoadClip(cfg.fbxPath, cfg.idleClip);
            AnimationClip walk = LoadClip(cfg.fbxPath, cfg.walkClip);
            AnimationClip run  = LoadClip(cfg.fbxPath, cfg.runClip);

            if (idle == null || walk == null || run == null)
            {
                Debug.LogWarning($"[Setup] Clips no encontrados en {cfg.fbxPath} — idle={idle!=null} walk={walk!=null} run={run!=null}");
                fail++;
                continue;
            }

            AnimatorController ctrl = BuildController(cfg.ctrlPath, idle, walk, run);

            var existing = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(cfg.prefabPath);
            if (existing == null)
            {
                Debug.LogWarning($"[Setup] Prefab no encontrado: {cfg.prefabPath}");
                fail++;
                continue;
            }

            using (var scope = new PrefabUtility.EditPrefabContentsScope(cfg.prefabPath))
            {
                GameObject root = scope.prefabContentsRoot;
                Animator anim = root.GetComponentInChildren<Animator>();
                if (anim == null) anim = root.AddComponent<Animator>();
                anim.runtimeAnimatorController = ctrl;
            }

            ok++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"[SetupToyAnimators] Listo — OK: {ok}, Fallos: {fail}");
    }

    static AnimatorController BuildController(string ctrlPath, AnimationClip idle, AnimationClip walk, AnimationClip run)
    {
        var existing = AssetDatabase.LoadAssetAtPath<AnimatorController>(ctrlPath);
        if (existing != null) AssetDatabase.DeleteAsset(ctrlPath);

        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
        ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);

        var sm = ctrl.layers[0].stateMachine;
        var stIdle = sm.AddState("Idle"); stIdle.motion = idle;
        var stWalk = sm.AddState("Walk"); stWalk.motion = walk;
        var stRun  = sm.AddState("Run");  stRun.motion  = run;
        sm.defaultState = stIdle;

        AddTrans(stIdle, stWalk, AnimatorConditionMode.Greater, 0.1f);
        AddTrans(stWalk, stIdle, AnimatorConditionMode.Less,    0.1f);
        AddTrans(stWalk, stRun,  AnimatorConditionMode.Greater, 0.5f);
        AddTrans(stRun,  stWalk, AnimatorConditionMode.Less,    0.5f);

        AssetDatabase.SaveAssets();
        return ctrl;
    }

    static void AddTrans(AnimatorState from, AnimatorState to, AnimatorConditionMode mode, float threshold)
    {
        var t = from.AddTransition(to);
        t.AddCondition(mode, threshold, "Speed");
        t.hasExitTime = false;
        t.duration = 0.1f;
    }

    static AnimationClip LoadClip(string fbxPath, string clipName)
    {
        foreach (Object a in AssetDatabase.LoadAllAssetsAtPath(fbxPath))
            if (a is AnimationClip clip && clip.name == clipName)
                return clip;
        return null;
    }
}
