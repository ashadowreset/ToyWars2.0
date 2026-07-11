using System.Text;
using Fusion;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BuildSceneDebugger : MonoBehaviour
{
    private TMP_Text debugText;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        CreateDebugUI();

        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
        SceneManager.activeSceneChanged += OnActiveSceneChanged;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        SceneManager.activeSceneChanged -= OnActiveSceneChanged;
    }

    private void Update()
    {
        if (debugText == null)
            return;

        StringBuilder sb = new StringBuilder();

        Scene activeScene = SceneManager.GetActiveScene();

        sb.AppendLine("=== BUILD SCENE DEBUG ===");
        sb.AppendLine($"Active Scene: {activeScene.name}");
        sb.AppendLine($"Active Index: {activeScene.buildIndex}");
        sb.AppendLine($"Loaded Scenes: {SceneManager.sceneCount}");

        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);

            sb.AppendLine(
                $"[{i}] {scene.name} | " +
                $"Loaded: {scene.isLoaded} | " +
                $"Active: {scene == activeScene}"
            );
        }

        NetworkRunner[] runners =
            FindObjectsByType<NetworkRunner>(
                FindObjectsSortMode.None
            );

        sb.AppendLine();
        sb.AppendLine($"Runners: {runners.Length}");

        foreach (NetworkRunner runner in runners)
        {
            sb.AppendLine(
                $"{runner.name} | " +
                $"ID: {runner.GetInstanceID()} | " +
                $"Running: {runner.IsRunning} | " +
                $"Server: {runner.IsServer} | " +
                $"SceneAuthority: {runner.IsSceneAuthority}"
            );
        }

        Camera[] cameras =
            FindObjectsByType<Camera>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );

        sb.AppendLine();
        sb.AppendLine($"Cameras: {cameras.Length}");

        foreach (Camera cam in cameras)
        {
            sb.AppendLine(
                $"{cam.name} | " +
                $"Scene: {cam.gameObject.scene.name} | " +
                $"Enabled: {cam.enabled} | " +
                $"Active: {cam.gameObject.activeInHierarchy} | " +
                $"Depth: {cam.depth}"
            );
        }

        debugText.text = sb.ToString();
    }

    private void CreateDebugUI()
    {
        GameObject canvasObject =
            new GameObject("BuildSceneDebugCanvas");

        canvasObject.transform.SetParent(transform, false);

        Canvas canvas = canvasObject.AddComponent<Canvas>();

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32760;

        GameObject textObject =
            new GameObject("BuildSceneDebugText");

        textObject.transform.SetParent(
            canvasObject.transform,
            false
        );

        debugText = textObject.AddComponent<TextMeshProUGUI>();

        debugText.fontSize = 18f;
        debugText.alignment = TextAlignmentOptions.TopLeft;
        debugText.raycastTarget = false;

        RectTransform rect = debugText.rectTransform;

        rect.anchorMin = new Vector2(0f, 0f);
        rect.anchorMax = new Vector2(1f, 1f);

        rect.offsetMin = new Vector2(20f, 20f);
        rect.offsetMax = new Vector2(-20f, -20f);
    }

    private void OnSceneLoaded(
        Scene scene,
        LoadSceneMode mode)
    {
        Debug.Log(
            $"[BUILD DEBUG] LOADED: {scene.name} | Mode: {mode}"
        );
    }

    private void OnSceneUnloaded(Scene scene)
    {
        Debug.Log(
            $"[BUILD DEBUG] UNLOADED: {scene.name}"
        );
    }

    private void OnActiveSceneChanged(
        Scene previous,
        Scene current)
    {
        Debug.Log(
            $"[BUILD DEBUG] ACTIVE CHANGED: " +
            $"{previous.name} -> {current.name}"
        );
    }
}
