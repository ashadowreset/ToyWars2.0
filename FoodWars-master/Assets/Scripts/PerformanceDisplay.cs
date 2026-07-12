using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PerformanceDisplay : MonoBehaviour
{
    public static PerformanceDisplay Instance { get; private set; }

    [Header("FPS")]
    [SerializeField] private float updateInterval = 0.5f;

    [Header("Statistics")]
    [SerializeField] private float ignoreFirstSeconds = 3f;

    private TMP_Text performanceText;

    private float accumulatedTime;
    private int accumulatedFrames;

    private float currentFPS;
    private float averageFPS;
    private float minFPS = float.MaxValue;
    private float maxFPS;

    private float totalFPSSum;
    private int fpsSampleCount;

    private float testTime;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        CreatePerformanceUI();

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Update()
    {
        float deltaTime = Time.unscaledDeltaTime;

        testTime += deltaTime;
        accumulatedTime += deltaTime;
        accumulatedFrames++;

        if (accumulatedTime < updateInterval)
            return;

        currentFPS = accumulatedFrames / accumulatedTime;

        accumulatedTime = 0f;
        accumulatedFrames = 0;

        if (testTime >= ignoreFirstSeconds)
        {
            RegisterFPSSample();
        }

        UpdatePerformanceText();
    }

    private void RegisterFPSSample()
    {
        totalFPSSum += currentFPS;
        fpsSampleCount++;

        averageFPS = totalFPSSum / fpsSampleCount;

        if (currentFPS < minFPS)
            minFPS = currentFPS;

        if (currentFPS > maxFPS)
            maxFPS = currentFPS;
    }

    private void CreatePerformanceUI()
    {
        // =====================================================
        // CANVAS
        // =====================================================

        GameObject canvasObject =
            new GameObject("PerformanceCanvas");

        canvasObject.transform.SetParent(
            transform,
            false
        );

        Canvas canvas =
            canvasObject.AddComponent<Canvas>();

        canvas.renderMode =
            RenderMode.ScreenSpaceOverlay;

        canvas.sortingOrder = 32750;

        CanvasScaler canvasScaler =
            canvasObject.AddComponent<CanvasScaler>();

        canvasScaler.uiScaleMode =
            CanvasScaler.ScaleMode.ScaleWithScreenSize;

        canvasScaler.referenceResolution =
            new Vector2(1920f, 1080f);

        canvasScaler.screenMatchMode =
            CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;

        canvasScaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();

        // =====================================================
        // TEXT
        // =====================================================

        GameObject textObject = new GameObject("PerformanceText");

        textObject.transform.SetParent(
            canvasObject.transform,
            false
        );

        performanceText =
            textObject.AddComponent<TextMeshProUGUI>();

        performanceText.fontSize = 24f;

        performanceText.alignment =
            TextAlignmentOptions.TopLeft;

        performanceText.raycastTarget = false;

        performanceText.text =
            "FPS Current: Calculando...\n" +
            "FPS Average: Calculando...\n" +
            "FPS Min: Calculando...\n" +
            "FPS Max: Calculando...\n" +
            $"Resolution: {Screen.width} x {Screen.height}";

        // =====================================================
        // RECT TRANSFORM
        // =====================================================

        RectTransform rect =
            performanceText.rectTransform;

        rect.anchorMin =
            new Vector2(0f, 1f);

        rect.anchorMax =
            new Vector2(0f, 1f);

        rect.pivot =
            new Vector2(0f, 1f);

        rect.anchoredPosition =
            new Vector2(20f, -20f);

        rect.sizeDelta =
            new Vector2(650f, 250f);
    }

    private void UpdatePerformanceText()
    {
        if (performanceText == null) return;
        Resolution resolution = Screen.currentResolution;
        string minFPSDisplay =
            fpsSampleCount > 0
                ? minFPS.ToString("F1")
                : "Calculando...";

        string maxFPSDisplay =
            fpsSampleCount > 0
                ? maxFPS.ToString("F1")
                : "Calculando...";

        string averageFPSDisplay =
            fpsSampleCount > 0
                ? averageFPS.ToString("F1")
                : "Calculando...";

        performanceText.text =
            $"FPS Current: {currentFPS:F1}\n" +
            $"FPS Average: {averageFPSDisplay}\n" +
            $"FPS Min: {minFPSDisplay}\n" +
            $"FPS Max: {maxFPSDisplay}\n" +
            $"Resolution: {Screen.width} x {Screen.height}\n" +
            $"Refresh Rate: " +
            $"{resolution.refreshRateRatio.value:F1} Hz\n" +
            $"Test Time: {testTime:F1} s";
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (Instance == this) Instance = null;
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ResetStatistics();
        Debug.Log(
            $"[PERFORMANCE] Iniciando medición de escena: {scene.name}"
        );
    }
    private void ResetStatistics()
    {
        accumulatedTime = 0f;
        accumulatedFrames = 0;

        currentFPS = 0f;
        averageFPS = 0f;

        minFPS = float.MaxValue;
        maxFPS = 0f;

        totalFPSSum = 0f;
        fpsSampleCount = 0;

        testTime = 0f;
    }
}