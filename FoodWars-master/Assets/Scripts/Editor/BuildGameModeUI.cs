using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;

public class BuildGameModeUI
{
    [MenuItem("FoodWars/Reconstruir UI GameModeScene")]
    static void Build()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/GameModeSelectScene.unity");

        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (go.transform.parent == null &&
                (go.name == "Canvas" || go.name == "EventSystem" || go.name == "BG"))
                Object.DestroyImmediate(go);
        }

        var esGo = new GameObject("EventSystem");
        esGo.AddComponent<EventSystem>();
        esGo.AddComponent<StandaloneInputModule>();

        var canvasGo = new GameObject("Canvas");
        var canvas   = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode         = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasGo.AddComponent<GraphicRaycaster>();

        var bg = MakeImage(canvasGo.transform, "BG", Color.black);
        SetAnchors(bg.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);

        var title = MakeText(canvasGo.transform, "Title", "Modo de Juego", 80, FontStyles.Bold, Color.white);
        var trt   = title.GetComponent<RectTransform>();
        trt.anchorMin = new Vector2(0f, 0.84f);
        trt.anchorMax = new Vector2(1f, 1f);
        trt.offsetMin = trt.offsetMax = Vector2.zero;

        var panel = MakeImage(canvasGo.transform, "Panel", new Color(0.12f, 0.12f, 0.12f));
        var prt   = panel.GetComponent<RectTransform>();
        prt.anchorMin = new Vector2(0.03f, 0.1f);
        prt.anchorMax = new Vector2(0.97f, 0.83f);
        prt.offsetMin = prt.offsetMax = Vector2.zero;

        MakeModeButton(panel.transform, "Btn_1v1",   "1 vs 1",  new Vector2(0.02f, 0.05f), new Vector2(0.32f, 0.95f), 0);
        MakeModeButton(panel.transform, "Btn_1vIA",  "1 vs IA", new Vector2(0.35f, 0.05f), new Vector2(0.65f, 0.95f), 1);
        var torneoGo = MakeModeButton(panel.transform, "Btn_Torneo", "Torneo", new Vector2(0.68f, 0.05f), new Vector2(0.98f, 0.95f), 2);
        var sub      = MakeText(torneoGo.transform, "Sub_Torneo", "1 vs 1", 28, FontStyles.Normal, new Color(0.5f, 0.5f, 0.5f));
        SetAnchors(sub.GetComponent<RectTransform>(), new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.30f));

        var menuGo  = MakeMenuButton(canvasGo.transform, "Btn_Menu", "Menú Principal", "MenuScene");
        var mrt     = menuGo.GetComponent<RectTransform>();
        mrt.anchorMin = new Vector2(0.35f, 0.02f);
        mrt.anchorMax = new Vector2(0.65f, 0.09f);
        mrt.offsetMin = mrt.offsetMax = Vector2.zero;

        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("[FoodWars] UI GameModeScene reconstruida en la hierarchy.");
    }

    static GameObject MakeImage(Transform parent, string name, Color color)
    {
        var go  = new GameObject(name);
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = color;
        go.AddComponent<RectTransform>();
        return go;
    }

    static GameObject MakeText(Transform parent, string goName, string text, float size, FontStyles style, Color color)
    {
        var go  = new GameObject(goName);
        go.transform.SetParent(parent, false);
        var tmp         = go.AddComponent<TextMeshProUGUI>();
        tmp.text        = text;
        tmp.fontSize    = size;
        tmp.fontStyle   = style;
        tmp.color       = color;
        tmp.alignment   = TextAlignmentOptions.Center;
        return go;
    }

    static GameObject MakeModeButton(Transform parent, string goName, string label, Vector2 anchorMin, Vector2 anchorMax, int mode)
    {
        var go  = new GameObject(goName);
        go.transform.SetParent(parent, false);
        var rt  = go.AddComponent<RectTransform>();
        rt.anchorMin  = anchorMin;
        rt.anchorMax  = anchorMax;
        rt.offsetMin  = rt.offsetMax = Vector2.zero;

        var img   = go.AddComponent<Image>();
        img.color = new Color(0.18f, 0.18f, 0.18f);

        var btn    = go.AddComponent<Button>();
        var colors = btn.colors;
        colors.highlightedColor = new Color(0.3f, 0.5f, 0.8f);
        colors.pressedColor     = new Color(0.2f, 0.35f, 0.65f);
        btn.colors = colors;

        var gmb  = go.AddComponent<GameModeButton>();
        gmb.mode = mode;

        var textGo = MakeText(go.transform, "Label", label, 60, FontStyles.Bold, Color.white);
        SetAnchors(textGo.GetComponent<RectTransform>(), new Vector2(0.05f, 0.35f), new Vector2(0.95f, 0.95f));

        return go;
    }

    static GameObject MakeMenuButton(Transform parent, string goName, string label, string sceneName)
    {
        var go  = new GameObject(goName);
        go.transform.SetParent(parent, false);
        go.AddComponent<RectTransform>();

        var img   = go.AddComponent<Image>();
        img.color = new Color(0.2f, 0.2f, 0.2f, 0.9f);

        var btn = go.AddComponent<Button>();
        var nav = go.AddComponent<MenuSceneButton>();
        nav.targetScene = sceneName;

        var textGo = MakeText(go.transform, "Label", label, 36, FontStyles.Bold, Color.white);
        SetAnchors(textGo.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);

        return go;
    }

    static void SetAnchors(RectTransform rt, Vector2 min, Vector2 max)
    {
        rt.anchorMin  = min;
        rt.anchorMax  = max;
        rt.offsetMin  = rt.offsetMax = Vector2.zero;
    }
}
