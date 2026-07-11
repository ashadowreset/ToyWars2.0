using System.Collections.Generic;
using System.Threading.Tasks;
using Fusion;
using Fusion.Sockets;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OnlineLobbyManager : MonoBehaviour, INetworkRunnerCallbacks
{
    [Header("Network")]
    private NetworkRunner runner => NetworkRunnerManager.Instance.Runner;

    [Header("UI")]
    [SerializeField] private TMP_InputField roomNameInput;
    [SerializeField] private TMP_Text statusText;

    [Header("Online Levels")]
    [SerializeField] private string[] onlineLevels;

    private bool isStartingGame;
    private bool callbacksRegistered;
    private bool matchStarted;

    private void Awake()
    {
        if (runner == null)
        {
            Debug.LogError("No se encontró NetworkRunner.");
            return;
        }
        RegisterCallbacks();
        SetStatus(runner.IsRunning ? "Conectado" : "Desconectado");
    }

    private void OnDestroy()
    {
        UnregisterCallbacks();
    }
    private void RegisterCallbacks()
    {
        if (runner == null || callbacksRegistered) return;
        runner.AddCallbacks(this);
        callbacksRegistered = true;
    }

    private void UnregisterCallbacks()
    {
        if (runner == null || !callbacksRegistered) return;
        runner.RemoveCallbacks(this);
        callbacksRegistered = false;
    }

    //=========================================================
    // CREATE / JOIN
    //=========================================================

    public async void CreateRoom()
    {
        if (isStartingGame) return;
        await StartGame(GameMode.Host);
    }

    public async void JoinRoom()
    {
        if (isStartingGame) return;
        await StartGame(GameMode.Client);
    }
    private async Task StartGame(GameMode mode)
    {
        if (runner == null)
        {
            Debug.LogError("NetworkRunner no disponible.");
            return;
        }
        if (runner.IsRunning)
        {
            SetStatus("Ya conectado");
            return;
        }
        isStartingGame = true;
        SetStatus("Conectando...");
        string roomName = "Sala";
        if (roomNameInput != null && !string.IsNullOrWhiteSpace(roomNameInput.text)) roomName = roomNameInput.text.Trim();
        NetworkSceneManagerDefault sceneManager = runner.GetComponent<NetworkSceneManagerDefault>();

        if (sceneManager == null)
        {
            Debug.LogError("El NetworkRunner no tiene NetworkSceneManagerDefault.");
            isStartingGame = false;
            SetStatus("Error SceneManager");
            return;
        }
        StartGameArgs args = new StartGameArgs()
        {
            GameMode = mode,
            SessionName = roomName,
            PlayerCount = 2,
            SceneManager = sceneManager
        };
        // SOLO EL HOST define la escena inicial.
        if (mode == GameMode.Host) args.Scene = SceneRef.FromIndex(SceneManager.GetActiveScene().buildIndex);
        
        Debug.Log(
            $"START GAME | " +
            $"Mode: {mode} | " +
            $"Scene: {SceneManager.GetActiveScene().name} | " +
            $"SceneIndex: {SceneManager.GetActiveScene().buildIndex} | " +
            $"RunnerID: {runner.GetInstanceID()} | " +
            $"SceneManager: {sceneManager.GetInstanceID()}"
        );

        StartGameResult result = await runner.StartGame(args);
        isStartingGame = false;

        if (!result.Ok)
        {
            Debug.LogError($"START GAME ERROR | {result.ShutdownReason}");
            SetStatus("Error");
            return;
        }

        Debug.Log(
            $"START GAME OK | " +
            $"Mode: {mode} | " +
            $"IsServer: {runner.IsServer} | " +
            $"IsSceneAuthority: {runner.IsSceneAuthority}"
        );

        SetStatus(
            mode == GameMode.Host
                ? "Esperando jugador..."
                : "Conectado"
        );
    }


    //=========================================================
    // MATCH
    //=========================================================

    public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
    {
        int players = CountPlayers(runner);
        SetStatus($"Jugadores {players}/2");
        if (!runner.IsServer) return;
        if (matchStarted) return;
        if (players < 2) return;
        matchStarted = true;
        LoadRandomLevel();
    }

    private int CountPlayers(NetworkRunner runner)
    {
        int count = 0;
        foreach (PlayerRef p in runner.ActivePlayers)
            count++;
        return count;
    }

    private void LoadRandomLevel()
    {
        if (onlineLevels == null || onlineLevels.Length == 0)
        {
            Debug.LogError("No hay niveles configurados.");
            return;
        }

        int randomIndex = Random.Range(0, onlineLevels.Length);
        int buildIndex = FindSceneBuildIndex(onlineLevels[randomIndex]);
        if (buildIndex < 0)
        {
            Debug.LogError("Nivel no encontrado.");
            return;
        }
        Debug.Log("Cargando: " + onlineLevels[randomIndex]);
        runner.LoadScene(SceneRef.FromIndex(buildIndex),LoadSceneMode.Single);
    }

    private int FindSceneBuildIndex(string sceneName)
    {
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(i);
            string name = System.IO.Path.GetFileNameWithoutExtension(path);
            if (name == sceneName) return i;
        }

        return -1;
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(0);
    }

    private void SetStatus(string text)
    {
        if (statusText != null) statusText.text = text;
    }

    //=========================================================
    // CALLBACKS
    //=========================================================

    public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
    {
        SetStatus($"Jugadores {CountPlayers(runner)}/2");
    }

    public void OnShutdown(NetworkRunner runner, ShutdownReason reason)
    {
        matchStarted = false;
        isStartingGame = false;
        SetStatus("Desconectado");
    }

    public void OnConnectedToServer(NetworkRunner runner)
    {
        SetStatus("Conectado");
    }

    public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason)
    {
        matchStarted = false;
        isStartingGame = false;
        SetStatus("Desconectado");
    }

    public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason)
    {
        isStartingGame = false;
        SetStatus("Error");
    }

    public void OnInput(NetworkRunner runner, NetworkInput input) { }
    public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }
    public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) { }
    public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message) { }
    public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList) { }
    public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data) { }
    public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken) { }
    public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, System.ReadOnlySpan<byte> data) { }
    public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress) { }
    public void OnSceneLoadStart(NetworkRunner runner) { }
    public void OnSceneLoadDone(NetworkRunner runner) { }
    public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
    public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
}