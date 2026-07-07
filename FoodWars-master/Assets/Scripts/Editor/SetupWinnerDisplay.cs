#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SetupWinnerDisplay
{
    private const string CharSelectScene = "Assets/Scenes/CharacterSelectScene.unity";
    private const string VictoryScene    = "Assets/Scenes/VictoryScreen.unity";

    [MenuItem("FoodWars/Setup Winner Display (Victoria)")]
    public static void RunSetup()
    {
        var charScene = EditorSceneManager.OpenScene(CharSelectScene, OpenSceneMode.Single);
        var selector  = Object.FindFirstObjectByType<VisualCharacterSelector>();
        if (selector == null || selector.characterDatabase == null)
        {
            Debug.LogError("[WinnerDisplay] No se encontró VisualCharacterSelector.");
            return;
        }

        var prefabs = new List<GameObject>();
        var clips   = new List<AnimationClip>();

        foreach (var entry in selector.characterDatabase)
        {
            GameObject prefab = entry.prefab;
            prefabs.Add(prefab);

            AnimationClip wave = FindWaveClip(prefab);
            clips.Add(wave);
        }

        var victoryScene = EditorSceneManager.OpenScene(VictoryScene, OpenSceneMode.Single);
        var winManager   = GameObject.Find("WinManager");
        if (winManager == null)
        {
            Debug.LogError("[WinnerDisplay] No se encontró WinManager en VictoryScreen.");
            return;
        }

        var display = winManager.GetComponent<WinnerDisplay>();
        if (display == null) display = winManager.AddComponent<WinnerDisplay>();

        display.characterPrefabs = prefabs.ToArray();
        display.waveClips        = clips.ToArray();

        EditorUtility.SetDirty(display);
        EditorSceneManager.MarkSceneDirty(victoryScene);
        EditorSceneManager.SaveOpenScenes();

        Debug.Log($"[WinnerDisplay] Listo: {prefabs.Count} personajes asignados.");
    }

    static AnimationClip FindWaveClip(GameObject prefab)
    {
        if (prefab == null) return null;

        string fbxPath = GetModelPath(prefab);
        if (string.IsNullOrEmpty(fbxPath)) return null;

        var all = AssetDatabase.LoadAllAssetsAtPath(fbxPath);
        foreach (var a in all)
        {
            if (a is AnimationClip clip &&
                clip.name.ToLower().Contains("wave") &&
                !clip.name.StartsWith("__preview"))
                return clip;
        }
        return null;
    }

    static string GetModelPath(GameObject prefab)
    {
        var smr = prefab.GetComponentInChildren<SkinnedMeshRenderer>(true);
        if (smr != null && smr.sharedMesh != null)
        {
            string p = AssetDatabase.GetAssetPath(smr.sharedMesh);
            if (!string.IsNullOrEmpty(p)) return p;
        }

        var mf = prefab.GetComponentInChildren<MeshFilter>(true);
        if (mf != null && mf.sharedMesh != null)
        {
            string p = AssetDatabase.GetAssetPath(mf.sharedMesh);
            if (!string.IsNullOrEmpty(p)) return p;
        }

        var anim = prefab.GetComponentInChildren<Animator>(true);
        if (anim != null && anim.avatar != null)
        {
            string p = AssetDatabase.GetAssetPath(anim.avatar);
            if (!string.IsNullOrEmpty(p)) return p;
        }

        return null;
    }
}
#endif
