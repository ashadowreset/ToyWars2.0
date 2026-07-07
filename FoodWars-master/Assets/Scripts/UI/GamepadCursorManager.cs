using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GamepadCursorManager : MonoBehaviour
{
    [Header("Tamaño")]
    public float cursorSize = 36f;
    public Sprite cursorSprite;

    [Header("Colores P1")]
    public Color p1MouseColor = new Color(0.1f, 0.9f, 0.1f, 0.95f);
    public Color p1GamepadColor = new Color(0.1f, 0.4f, 1.0f, 0.95f);

    [Header("Colores P2")]
    public Color p2KeyboardColor = new Color(1.0f, 0.9f, 0.1f, 0.95f);
    public Color p2GamepadColor = new Color(0.9f, 0.1f, 0.1f, 0.95f);

    [Header("Opciones")]
    public float moveSpeed = 900f;
    public float autoHideTime = 2.5f;

    private static GamepadCursorManager _instance;
    private Canvas _canvas;
    private CursorData _c1, _c2;
    private Vector3 lastMousePos;

    public static int LastClickingPlayer = 1;

    private class CursorData
    {
        public RectTransform rect;
        public Image image;
        public bool isP1;
        public Color colorKB;
        public Color colorGP;
        public string gpAxisH, gpAxisV;
        public KeyCode gpConfirm, gpBack;
        public bool hasGamepad;
        public GameObject hoveredGo;
        public float lastInputTime;
    }

    void Awake()
    {
        if (_instance != null) { Destroy(gameObject); return; }
        _instance = this;
        DontDestroyOnLoad(gameObject);

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined;
        lastMousePos = Input.mousePosition;

        CreateCanvas();
    }

    void Start() => RefreshCursors();

    void Update()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        bool isGameplay = (sceneName.StartsWith("Level") && sceneName != "LevelSelector") || sceneName == "LudmilaScene";

        if (isGameplay)
        {
            _canvas.enabled = false;
            return;
        }

        _canvas.enabled = true;

        if (EventSystem.current != null && EventSystem.current.sendNavigationEvents)
            EventSystem.current.sendNavigationEvents = false;

        if (Time.frameCount % 120 == 0) RefreshCursors();

        TickCursor(_c1);
        TickCursor(_c2);

        lastMousePos = Input.mousePosition;
    }

    public static int GetClickingPlayer()
    {
        if (_instance == null || _instance._c1 == null || _instance._c2 == null) return LastClickingPlayer;

        bool p1Clicked = _instance._c1.hasGamepad ? Input.GetKeyDown(_instance._c1.gpConfirm) : Input.GetMouseButtonDown(0);
        bool p2Clicked = _instance._c2.hasGamepad ? Input.GetKeyDown(_instance._c2.gpConfirm) : (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter));

        if (p1Clicked && !p2Clicked) return 1;
        if (p2Clicked && !p1Clicked) return 2;

        return LastClickingPlayer;
    }

    void RefreshCursors()
    {
        string[] joys = Input.GetJoystickNames();
        _c1.hasGamepad = joys.Length > 0 && !string.IsNullOrEmpty(joys[0]);
        _c2.hasGamepad = joys.Length > 1 && !string.IsNullOrEmpty(joys[1]);
    }

    void CreateCanvas()
    {
        var go = new GameObject("CursorCanvas");
        go.transform.SetParent(transform);
        _canvas = go.AddComponent<Canvas>();
        _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        _canvas.sortingOrder = 9999;
        go.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
        go.AddComponent<GraphicRaycaster>();
        DontDestroyOnLoad(go);

        _c1 = CreateCursorData("Cursor_P1", true,
            p1MouseColor, p1GamepadColor,
            "Joy1Horizontal", "Joy1Vertical",
            KeyCode.Joystick1Button0, KeyCode.Joystick1Button1);

        _c2 = CreateCursorData("Cursor_P2", false,
            p2KeyboardColor, p2GamepadColor,
            "Joy2Horizontal", "Joy2Vertical",
            KeyCode.Joystick2Button0, KeyCode.Joystick2Button1);

        Vector2 center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        _c1.rect.anchoredPosition = center;
        _c2.rect.anchoredPosition = center + new Vector2(24, -24);
    }

    CursorData CreateCursorData(string goName, bool isP1,
        Color colorKB, Color colorGP,
        string axisH, string axisV,
        KeyCode confirm, KeyCode back)
    {
        var go = new GameObject(goName);
        go.transform.SetParent(_canvas.transform, false);

        var img = go.AddComponent<Image>();
        img.sprite = cursorSprite ?? CreateCursorSprite();
        img.color = colorKB;
        img.raycastTarget = false;
        img.enabled = false;

        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(cursorSize, cursorSize);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.zero;

        return new CursorData
        {
            rect = rt,
            image = img,
            isP1 = isP1,
            colorKB = colorKB,
            colorGP = colorGP,
            gpAxisH = axisH,
            gpAxisV = axisV,
            gpConfirm = confirm,
            gpBack = back,
            hasGamepad = false,
            lastInputTime = -99f
        };
    }

    void TickCursor(CursorData c)
    {
        Vector2 pos = c.rect.anchoredPosition;
        bool inputDetected = false;
        bool usedGamepad = false;

        if (c.hasGamepad)
        {
            float h = 0f, v = 0f;
            try { h = Input.GetAxisRaw(c.gpAxisH); } catch { }
            try { v = Input.GetAxisRaw(c.gpAxisV); } catch { }

            if (Mathf.Abs(h) > 0.1f || Mathf.Abs(v) > 0.1f || Input.GetKeyDown(c.gpConfirm) || Input.GetKeyDown(c.gpBack))
            {
                inputDetected = true;
                usedGamepad = true;
                pos.x = Mathf.Clamp(pos.x + h * moveSpeed * Time.deltaTime, 0, Screen.width);
                pos.y = Mathf.Clamp(pos.y + v * moveSpeed * Time.deltaTime, 0, Screen.height);
                c.image.color = c.colorGP;
            }
        }

        if (c.isP1)
        {
            bool mouseMoved = Vector3.Distance(Input.mousePosition, lastMousePos) > 0.5f || Input.GetMouseButtonDown(0) || Input.GetMouseButton(0);
            if (mouseMoved)
            {
                inputDetected = true;
                pos = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
                c.image.color = c.colorKB;
            }
        }
        else if (!usedGamepad)
        {
            float h = 0f, v = 0f;
            if (Input.GetKey(KeyCode.RightArrow)) { h = 1f; inputDetected = true; }
            if (Input.GetKey(KeyCode.LeftArrow)) { h = -1f; inputDetected = true; }
            if (Input.GetKey(KeyCode.UpArrow)) { v = 1f; inputDetected = true; }
            if (Input.GetKey(KeyCode.DownArrow)) { v = -1f; inputDetected = true; }

            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                inputDetected = true;

            if (inputDetected)
            {
                pos.x = Mathf.Clamp(pos.x + h * moveSpeed * Time.deltaTime, 0, Screen.width);
                pos.y = Mathf.Clamp(pos.y + v * moveSpeed * Time.deltaTime, 0, Screen.height);
                c.image.color = c.colorKB;
            }
        }

        if (inputDetected)
        {
            c.lastInputTime = Time.time;
        }

        bool shouldBeVisible = (Time.time - c.lastInputTime) < autoHideTime;
        c.image.enabled = shouldBeVisible;
        c.rect.anchoredPosition = pos;

        if (!shouldBeVisible) return;

        var pointerData = new PointerEventData(EventSystem.current) { position = pos };
        var results = new List<RaycastResult>();
        EventSystem.current?.RaycastAll(pointerData, results);

        GameObject newHovered = results.Count > 0 ? results[0].gameObject : null;
        if (newHovered != c.hoveredGo)
        {
            if (c.hoveredGo != null)
                ExecuteEvents.ExecuteHierarchy(c.hoveredGo, pointerData, ExecuteEvents.pointerExitHandler);
            if (newHovered != null)
                ExecuteEvents.ExecuteHierarchy(newHovered, pointerData, ExecuteEvents.pointerEnterHandler);
            c.hoveredGo = newHovered;
        }

        bool clicked = usedGamepad
            ? Input.GetKeyDown(c.gpConfirm)
            : c.isP1
                ? Input.GetMouseButtonDown(0)
                : Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);

        if (clicked && c.hoveredGo != null)
        {
            LastClickingPlayer = c.isP1 ? 1 : 2;
            ExecuteEvents.ExecuteHierarchy(c.hoveredGo, pointerData, ExecuteEvents.pointerClickHandler);
        }

        bool back = usedGamepad
            ? Input.GetKeyDown(c.gpBack)
            : c.isP1
                ? Input.GetKeyDown(KeyCode.Escape)
                : false;

        if (back)
        {
            var backBtn = GameObject.Find("GobackButton") ?? GameObject.Find("BackButton");
            if (backBtn != null)
                ExecuteEvents.ExecuteHierarchy(backBtn, pointerData, ExecuteEvents.pointerClickHandler);
        }
    }

    static Sprite CreateCursorSprite()
    {
        int size = 64;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float r = size * 0.5f;
        float cx = r, cy = r;
        float outerR = r - 1f;
        float innerR = r - 7f;

        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                float a = (d <= outerR && d >= innerR) ? 1f : 0f;
                if (d > outerR - 1f && d <= outerR) a = outerR - d;
                if (d < innerR + 1f && d >= innerR) a = d - innerR;
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), Vector2.one * 0.5f);
    }
}
