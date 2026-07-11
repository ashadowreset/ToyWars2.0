#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

[InitializeOnLoad]
public static class SetupMenuButtonHover
{
    private struct ButtonSetup
    {
        public string goName;
        public string normalPath;
        public string hoverPath;
    }

    private static readonly ButtonSetup[] Buttons =
    {
        new ButtonSetup {
            goName     = "PlayButton",
            normalPath = "Assets/Assets/Botons/Jugar/Boton Jugar - Preseleccionado.png",
            hoverPath  = "Assets/Assets/Botons/Jugar/Boton Jugar - Seleccionado.png"
        },
        new ButtonSetup {
            goName     = "OptionsButton ",
            normalPath = "Assets/Assets/Botons/opciones/Boton Opciones - Preseleccionado.png",
            hoverPath  = "Assets/Assets/Botons/opciones/Boton Opciones - Seleccionado.png"
        },
        new ButtonSetup {
            goName     = "CreditsButton ",
            normalPath = "Assets/Assets/Botons/Creditos/Boton Creditos - Preseleccionado.png",
            hoverPath  = "Assets/Assets/Botons/Creditos/Boton Creditos  - Seleccionado.png"
        },
        new ButtonSetup {
            goName     = "QuitButton",
            normalPath = "Assets/Assets/Botons/salir/Boton Salir - Preseleccionado.png",
            hoverPath  = "Assets/Assets/Botons/salir/Boton Salir - Seleccionado.png"
        },
        new ButtonSetup {
            goName     = "Controles",
            normalPath = "Assets/Assets/Botons/Controles/Boton Controles - Preseleccionado.png",
            hoverPath  = "Assets/Assets/Botons/Controles/Boton Controles - Seleccionado.png"
        },
        new ButtonSetup {
            goName     = "GobackButton",
            normalPath = "Assets/Assets/UI/Boton Volver - Preseleccionado.png",
            hoverPath  = "Assets/Assets/UI/Boton Volver - Seleccionado.png"
        },
    };

    private static readonly ButtonSetup[] GameModeButtons =
    {
        new ButtonSetup {
            goName     = "Btn_1v1",
            normalPath = "Assets/Assets/UI/1vs1 - Preseleccionado.png",
            hoverPath  = "Assets/Assets/UI/1vs1 - Seleccionado.png"
        },
        new ButtonSetup {
            goName     = "Btn_1vIA",
            normalPath = "Assets/Assets/UI/1vsIA - Preseleccionado.png",
            hoverPath  = "Assets/Assets/UI/1vsIA - Seleccionado.png"
        },
        new ButtonSetup {
            goName     = "Btn_Torneo",
            normalPath = "Assets/Assets/UI/Torneo - Preseleccionado.png",
            hoverPath  = "Assets/Assets/UI/Torneo - Seleccionado.png"
        },
    };

    static SetupMenuButtonHover()
    {
        EditorApplication.delayCall += RunSetup;
    }

    [MenuItem("FoodWars/Setup Hover Botones Menu")]
    public static void RunSetup()
    {
        if (EditorApplication.isPlaying) return;
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        Debug.Log($"[MenuHover] Escena activa: '{scene.name}'");

        bool isMenu     = scene.name.Contains("Menu") || scene.name.Contains("menu");
        bool isGameMode = scene.name.Contains("GameMode");

        if (!isMenu && !isGameMode)
        {
            Debug.Log("[MenuHover] No es escena con botones de hover, saltando.");
            return;
        }

        ButtonSetup[] set = isGameMode ? GameModeButtons : Buttons;
        bool anyChanged = false;

        foreach (var b in set)
        {

            GameObject go = GameObject.Find(b.goName)
                         ?? GameObject.Find(b.goName.TrimEnd());
            if (go == null)
            {
                Debug.LogWarning($"[MenuHover] No encontrado: '{b.goName}'");
                continue;
            }

            var hover = go.GetComponent<MenuButtonHover>();
            if (hover == null)
                hover = go.AddComponent<MenuButtonHover>();

            Sprite normalSpr = LoadSprite(b.normalPath);
            Sprite hoverSpr  = LoadSprite(b.hoverPath);

            Debug.Log($"[MenuHover] '{b.goName}' — normal={normalSpr?.name ?? "NULL"}, hover={hoverSpr?.name ?? "NULL"}");

            if (normalSpr != null) hover.normalSprite = normalSpr;
            if (hoverSpr  != null) hover.hoverSprite  = hoverSpr;

            var img = go.GetComponent<Image>();
            if (img != null && normalSpr != null) img.sprite = normalSpr;

            var btn = go.GetComponent<UnityEngine.UI.Button>();
            if (btn != null)
                btn.transition = UnityEngine.UI.Selectable.Transition.None;

            EditorUtility.SetDirty(go);
            anyChanged = true;
        }

        if (anyChanged)
        {
            EditorSceneManager.MarkSceneDirty(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
            Debug.Log("[MenuHover] Escena guardada con sprites asignados.");
        }
        else
        {
            Debug.LogWarning("[MenuHover] No se cambió nada.");
        }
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
