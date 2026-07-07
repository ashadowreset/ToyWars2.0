using UnityEditor;
using UnityEngine;

public static class FixToyRigs
{
    static readonly string[] ModelPaths = new[]
    {
        "Assets/Assets/Player Models/Animated Robot/Robot (1).fbx",
        "Assets/Assets/Player Models/Astronaut/Astronaut_FinnTheFrog.fbx",
        "Assets/Assets/Player Models/Astronaut (1)/Astronaut_FernandoTheFlamingo.fbx",
        "Assets/Assets/Player Models/Astronaut (2)/Astronaut_BarbaraTheBee.fbx",
        "Assets/Assets/Player Models/Blue Demon/BlueDemon.fbx",
        "Assets/Assets/Player Models/Cactoro/Cactoro.fbx",
        "Assets/Assets/Player Models/Demon/Demon.fbx",
        "Assets/Assets/Player Models/Fish/Fish.fbx",
        "Assets/Assets/Player Models/Mushroom King/MushroomKing.fbx",
        "Assets/Assets/Player Models/Ninja/Ninja.fbx",
        "Assets/Assets/Player Models/Panda/Panda.fbx",
        "Assets/Assets/Player Models/Rabbit/Rabbit_Bald.fbx",
    };

    [MenuItem("FoodWars/Revert Toy Rigs to Generic")]
    public static void RevertToGeneric()
    {
        int ok = 0;
        foreach (string path in ModelPaths)
        {
            ModelImporter mi = AssetImporter.GetAtPath(path) as ModelImporter;
            if (mi == null) { Debug.LogWarning($"No encontrado: {path}"); continue; }
            if (mi.animationType == ModelImporterAnimationType.Generic) { ok++; continue; }
            mi.animationType = ModelImporterAnimationType.Generic;
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            Debug.Log($"Revertido a Generic: {path}");
            ok++;
        }
        AssetDatabase.SaveAssets();
        Debug.Log($"[FixToyRigs] Revert listo — {ok} modelos.");
    }

    [MenuItem("FoodWars/Fix Toy Rigs to Humanoid")]
    public static void Run()
    {
        int ok = 0, fail = 0;
        foreach (string path in ModelPaths)
        {
            ModelImporter mi = AssetImporter.GetAtPath(path) as ModelImporter;
            if (mi == null) { Debug.LogWarning($"No encontrado: {path}"); fail++; continue; }
            if (mi.animationType == ModelImporterAnimationType.Human) { ok++; continue; }
            mi.animationType = ModelImporterAnimationType.Human;
            mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            Debug.Log($"Convertido a Humanoid: {path}");
            ok++;
        }
        AssetDatabase.SaveAssets();
        Debug.Log($"[FixToyRigs] Listo — OK: {ok}, Fallos: {fail}");
    }
}
