using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.SceneManagement;

public class GameModeManager : MonoBehaviour
{
    void Start()
    {
        var cam = Camera.main ?? FindFirstObjectByType<Camera>();
        if (cam != null)
        {
            cam.backgroundColor = Color.black;
            cam.clearFlags      = CameraClearFlags.SolidColor;
            cam.tag             = "MainCamera";
        }

        if (FindFirstObjectByType<EventSystem>() == null)
        {
            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<StandaloneInputModule>();
        }
    }

    public void StartMode(int mode)
    {
        PlayerPrefs.SetInt("VSAIMode",    mode == 1 ? 1 : 0);
        PlayerPrefs.SetInt("GameMode",    mode);
        PlayerPrefs.Save();
        SceneManager.LoadScene("CharacterSelectScene");
    }

    public void StartOnlineMode()
    {
        PlayerPrefs.SetInt("GameMode", 3);
        PlayerPrefs.Save();

        SceneManager.LoadScene("OnlineLobby");
    }

    GameObject MakeImage(Transform parent, string name, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = color;
        return go;
    }

    GameObject MakeText(Transform parent, string text, float size, FontStyles style, Color color)
    {
        var go = new GameObject("Text_" + text);
        go.transform.SetParent(parent, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        return go;
    }

    GameObject MakeBigButton(Transform parent, string label, Vector2 anchorMin, Vector2 anchorMax, UnityEngine.Events.UnityAction action)
    {
        var go = new GameObject("Btn_" + label);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
        rt.offsetMin = rt.offsetMax = Vector2.zero;

        var img = go.AddComponent<Image>();
        img.color = new Color(0.95f, 0.95f, 0.95f);
        var btn = go.AddComponent<Button>();
        var colors = btn.colors;
        colors.highlightedColor = new Color(0.75f, 0.9f, 1f);
        colors.pressedColor     = new Color(0.5f, 0.75f, 1f);
        btn.colors = colors;
        btn.onClick.AddListener(action);

        var textGo = MakeText(go.transform, label, 60, FontStyles.Bold, new Color(0.15f, 0.15f, 0.15f));
        var trt = textGo.GetComponent<RectTransform>();
        SetAnchors(trt, new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.95f));
        trt.offsetMin = trt.offsetMax = Vector2.zero;

        return go;
    }

    GameObject MakeButton(Transform parent, string label, UnityEngine.Events.UnityAction action)
    {
        var go = new GameObject("Btn_" + label);
        go.transform.SetParent(parent, false);
        go.AddComponent<RectTransform>();
        var img = go.AddComponent<Image>();
        img.color = new Color(0.2f, 0.2f, 0.2f, 0.85f);
        var btn = go.AddComponent<Button>();
        btn.onClick.AddListener(action);

        var textGo = MakeText(go.transform, label, 36, FontStyles.Bold, Color.white);
        var trt = textGo.GetComponent<RectTransform>();
        SetAnchors(trt, Vector2.zero, Vector2.one);
        trt.offsetMin = trt.offsetMax = Vector2.zero;

        return go;
    }

    void SetAnchors(RectTransform rt, Vector2 min, Vector2 max)
    {
        rt.anchorMin = min; rt.anchorMax = max;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }
}
