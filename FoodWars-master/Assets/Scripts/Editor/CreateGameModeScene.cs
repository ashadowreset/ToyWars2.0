using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class CreateGameModeScene
{
    [MenuItem("FoodWars/Crear GameModeSelectScene")]
    static void Create()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var camGo = new GameObject("Main Camera");
        var cam   = camGo.AddComponent<Camera>();
        cam.clearFlags       = CameraClearFlags.SolidColor;
        cam.backgroundColor  = new Color(0.4f, 0.85f, 0.55f);
        cam.orthographic     = false;
        cam.fieldOfView      = 60f;
        camGo.AddComponent<AudioListener>();

        var mgrGo = new GameObject("GameModeManager");
        mgrGo.AddComponent<GameModeManager>();

        string path = "Assets/Scenes/GameModeSelectScene.unity";
        EditorSceneManager.SaveScene(scene, path);

        var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        bool found = false;
        foreach (var s in list) if (s.path == path) { found = true; break; }
        if (!found)
        {
            list.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = list.ToArray();
        }

        Debug.Log("[FoodWars] GameModeSelectScene creada y agregada al Build Settings.");
    }
}
