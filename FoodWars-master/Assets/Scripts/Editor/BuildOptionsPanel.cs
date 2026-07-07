using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Events;

public class BuildOptionsPanel
{
    [MenuItem("FoodWars/Reconstruir OptionsPanel")]
    static void Build()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/MenuScene.unity");

        var optionsPanel = GameObject.Find("MenuManager/Canvas/OptionsPanel");
        if (optionsPanel == null) { Debug.LogError("[FoodWars] No se encontró OptionsPanel"); return; }

        foreach (Transform child in optionsPanel.transform)
            if (child.name != "GobackButton")
                Object.DestroyImmediate(child.gameObject);

        var resMgr = optionsPanel.GetComponent<ResolutionManager>();
        if (resMgr == null) resMgr = optionsPanel.AddComponent<ResolutionManager>();

        MakeText(optionsPanel.transform, "TitleText", "Opciones", 52, FontStyles.Bold,
            Color.white, new Vector2(0f, 0.80f), new Vector2(1f, 0.96f));

        MakeText(optionsPanel.transform, "ResLabel", "Resolución", 30, FontStyles.Normal,
            new Color(0.75f, 0.75f, 0.75f), new Vector2(0.1f, 0.62f), new Vector2(0.9f, 0.74f));

        var row = new GameObject("ResRow");
        row.transform.SetParent(optionsPanel.transform, false);
        var rowRt      = row.AddComponent<RectTransform>();
        rowRt.anchorMin = new Vector2(0.05f, 0.44f);
        rowRt.anchorMax = new Vector2(0.95f, 0.60f);
        rowRt.offsetMin = rowRt.offsetMax = Vector2.zero;

        var prevBtn = MakeArrowButton(row.transform, "BtnPrev", "◀",
            new Vector2(0f, 0f), new Vector2(0.15f, 1f));
        var nextBtn = MakeArrowButton(row.transform, "BtnNext", "▶",
            new Vector2(0.85f, 0f), new Vector2(1f, 1f));

        var valueGo  = new GameObject("ResValue");
        valueGo.transform.SetParent(row.transform, false);
        var valueTmp        = valueGo.AddComponent<TextMeshProUGUI>();
        valueTmp.text       = "1920 x 1080  (Full HD)";
        valueTmp.fontSize   = 26;
        valueTmp.color      = Color.white;
        valueTmp.alignment  = TextAlignmentOptions.Center;
        var valueRt         = valueGo.GetComponent<RectTransform>();
        valueRt.anchorMin   = new Vector2(0.15f, 0f);
        valueRt.anchorMax   = new Vector2(0.85f, 1f);
        valueRt.offsetMin   = valueRt.offsetMax = Vector2.zero;

        resMgr.resolutionLabel = valueTmp;

        UnityEventTools.AddPersistentListener(prevBtn.onClick,
            new UnityEngine.Events.UnityAction(resMgr.Prev));
        UnityEventTools.AddPersistentListener(nextBtn.onClick,
            new UnityEngine.Events.UnityAction(resMgr.Next));

        var goBack = optionsPanel.transform.Find("GobackButton");
        if (goBack != null) goBack.SetAsLastSibling();

        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        Debug.Log("[FoodWars] OptionsPanel reconstruido con selector de resolución ◀ ▶.");
    }

    static void MakeText(Transform parent, string goName, string text, float size,
        FontStyles style, Color color, Vector2 anchorMin, Vector2 anchorMax)
    {
        var go      = new GameObject(goName);
        go.transform.SetParent(parent, false);
        var tmp     = go.AddComponent<TextMeshProUGUI>();
        tmp.text    = text; tmp.fontSize = size;
        tmp.fontStyle = style; tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        var rt      = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    static Button MakeArrowButton(Transform parent, string goName, string arrow,
        Vector2 anchorMin, Vector2 anchorMax)
    {
        var go   = new GameObject(goName);
        go.transform.SetParent(parent, false);
        var rt   = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
        rt.offsetMin = rt.offsetMax = Vector2.zero;

        var img  = go.AddComponent<Image>();
        img.color = new Color(0.2f, 0.2f, 0.2f);
        var btn  = go.AddComponent<Button>();
        var colors = btn.colors;
        colors.highlightedColor = new Color(0.4f, 0.4f, 0.6f);
        colors.pressedColor     = new Color(0.25f, 0.25f, 0.45f);
        btn.colors = colors;

        var txtGo  = new GameObject("Text");
        txtGo.transform.SetParent(go.transform, false);
        var tmp    = txtGo.AddComponent<TextMeshProUGUI>();
        tmp.text   = arrow; tmp.fontSize = 28;
        tmp.color  = Color.white; tmp.alignment = TextAlignmentOptions.Center;
        var trt    = txtGo.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
        trt.offsetMin = trt.offsetMax = Vector2.zero;

        return btn;
    }
}
