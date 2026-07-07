using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class SaveDemoAsLevel4
{
    [MenuItem("FoodWars/Guardar Demo1 como Level4")]
    static void SaveAsLevel4()
    {
        var currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (!currentScene.name.Contains("Demo 1"))
        {
            Debug.LogError("[FoodWars] Abri la escena Demo 1 primero.");
            return;
        }

        string level4Path = "Assets/Scenes/Level4.unity";
        EditorSceneManager.SaveScene(currentScene, level4Path, false);

        var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        bool alreadyIn = false;
        foreach (var s in scenes)
            if (s.path == level4Path) { alreadyIn = true; break; }

        if (!alreadyIn)
            scenes.Add(new EditorBuildSettingsScene(level4Path, true));

        EditorBuildSettings.scenes = scenes.ToArray();
        AssetDatabase.Refresh();
        Debug.Log("[FoodWars] Demo 1 guardada como Level4.unity y agregada al Build Settings.");
    }
}
