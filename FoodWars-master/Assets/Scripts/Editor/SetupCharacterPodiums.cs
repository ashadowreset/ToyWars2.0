#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class SetupCharacterPodiums
{
    private const string PreselPath = "Assets/Assets/UI/Preseleccionado Podio.png";
    private const string SelPath    = "Assets/Assets/UI/Seleccionado Podio.png";

    [MenuItem("FoodWars/Setup Podios Seleccion Personaje")]
    public static void RunSetup()
    {
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (!scene.name.Contains("CharacterSelect"))
        {
            Debug.LogWarning("[Podios] Abrí CharacterSelectScene primero.");
            return;
        }

        var manager = Object.FindFirstObjectByType<VisualCharacterSelector>();
        if (manager == null)
        {
            Debug.LogWarning("[Podios] No se encontró VisualCharacterSelector.");
            return;
        }

        Image p1Podium = FindImage("Image (2)");
        Image p2Podium = FindImage("Image (1)");

        Sprite presel = LoadSprite(PreselPath);
        Sprite sel    = LoadSprite(SelPath);

        manager.p1Podium          = p1Podium;
        manager.p2Podium          = p2Podium;
        manager.preselectedPodium = presel;
        manager.selectedPodium    = sel;

        if (p1Podium != null && presel != null) p1Podium.sprite = presel;
        if (p2Podium != null && presel != null) p2Podium.sprite = presel;

        Debug.Log($"[Podios] p1={p1Podium?.name ?? "NULL"}, p2={p2Podium?.name ?? "NULL"}, " +
                  $"presel={presel?.name ?? "NULL"}, sel={sel?.name ?? "NULL"}");

        EditorUtility.SetDirty(manager);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[Podios] Escena guardada.");
    }

    static Image FindImage(string goName)
    {
        var go = GameObject.Find("Canvas/" + goName) ?? GameObject.Find(goName);
        return go != null ? go.GetComponent<Image>() : null;
    }

    static Sprite LoadSprite(string path)
    {
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite != null) return sprite;

        var allAssets = AssetDatabase.LoadAllAssetsAtPath(path);
        foreach (var asset in allAssets)
            if (asset is Sprite s) return s;

        return null;
    }
}
#endif
