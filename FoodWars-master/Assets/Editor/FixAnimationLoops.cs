using UnityEditor;
using UnityEngine;

public static class FixAnimationLoops
{
    static readonly string[] FbxPaths = new[]
    {
        "Assets/Assets/Player Models/Ninja/Ninja.fbx",
        "Assets/Assets/Player Models/Panda/Panda.fbx",
        "Assets/Assets/Player Models/Demon/Demon.fbx",
        "Assets/Assets/Player Models/Fish/Fish.fbx",
        "Assets/Assets/Player Models/Cactoro/Cactoro.fbx",
        "Assets/Assets/Player Models/Blue Demon/BlueDemon.fbx",
        "Assets/Assets/Player Models/Mushroom King/MushroomKing.fbx",
        "Assets/Assets/Player Models/Rabbit/Rabbit_Bald.fbx",
        "Assets/Assets/Player Models/Astronaut/Astronaut_FinnTheFrog.fbx",
        "Assets/Assets/Player Models/Astronaut (1)/Astronaut_FernandoTheFlamingo.fbx",
        "Assets/Assets/Player Models/Astronaut (2)/Astronaut_BarbaraTheBee.fbx",
        "Assets/Assets/Player Models/Animated Robot/Robot (1).fbx",
    };

    // Clips that should loop
    static readonly string[] LoopClipKeywords = new[] { "Idle", "Walk", "Run", "Running", "Walking" };

    [MenuItem("FoodWars/Fix Animation Loops")]
    public static void Run()
    {
        int fixed_count = 0;

        foreach (string path in FbxPaths)
        {
            ModelImporter mi = AssetImporter.GetAtPath(path) as ModelImporter;
            if (mi == null) { Debug.LogWarning($"No encontrado: {path}"); continue; }

            // Use defaultClipAnimations to get Unity's auto-detected clips with correct frame ranges
            ModelImporterClipAnimation[] clips = mi.defaultClipAnimations;
            if (clips == null || clips.Length == 0)
            {
                Debug.LogWarning($"[FixLoops] Sin clips default: {path}");
                continue;
            }

            int loopCount = 0;
            foreach (var clip in clips)
            {
                // Short name after last '|'
                string shortName = clip.name.Contains("|")
                    ? clip.name.Substring(clip.name.LastIndexOf('|') + 1)
                    : clip.name;

                bool shouldLoop = false;
                foreach (string kw in LoopClipKeywords)
                    if (shortName.IndexOf(kw, System.StringComparison.OrdinalIgnoreCase) >= 0)
                    { shouldLoop = true; break; }

                clip.loopTime = shouldLoop;
                clip.loopPose = shouldLoop;
                if (shouldLoop) loopCount++;
            }

            mi.clipAnimations = clips;
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            Debug.Log($"[FixLoops] {System.IO.Path.GetFileName(path)}: {clips.Length} clips, {loopCount} en loop");
            fixed_count++;
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"[FixLoops] Listo — {fixed_count} modelos actualizados.");
    }
}
