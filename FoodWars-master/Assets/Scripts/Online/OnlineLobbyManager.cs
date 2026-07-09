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
    [SerializeField] private NetworkRunner runner;

    [Header("UI")]
    [SerializeField] private TMP_InputField roomNameInput;
    [SerializeField] private TMP_Text statusText;

    [Header("Scene")]
    [SerializeField]
    private string characterSelectScene = "OnlineCharacterSelect";

    private bool isStartingGame;
    private bool isLoadingCharacterSelect;
    private bool callbacksRegistered;

    private void Awake()
    {
        FindRunner();
        if (runner == null)
        {
            Debug.LogError("OnlineLobbyManager: No se encontró un NetworkRunner.");
            SetStatus("Error de red");
            return;
        }
        RegisterCallbacks();
        SetStatus(runner.IsRunning ? "Conectado" : "Desconectado");
    }

    private void OnDestroy()
    {
        UnregisterCallbacks();
    }

    // =========================================================
    // RUNNER
    // =========================================================
    private void FindRunner()
    {
        if (runner != null) return;
        if (NetworkRunnerManager.Instance != null) runner = NetworkRunnerManager.Instance.Runner;
        if (runner == null) runner = FindFirstObjectByType<NetworkRunner>();
    }

    private void RegisterCallbacks()
    {
        if (runner == null) return;
        if (callbacksRegistered) return;
        runner.AddCallbacks(this);
        callbacksRegistered = true;
    }

    private void UnregisterCallbacks()
    {
        if (runner == null) return;
        if (!callbacksRegistered) return;
        runner.RemoveCallbacks(this);
        callbacksRegistered = false;
    }
    // =========================================================
    // CREATE / JOIN
    // =========================================================
    public async void CreateRoom()
    {
        if (isStartingGame) return;
        string roomName = GetRoomName();
        await StartGame(GameMode.Host,roomName);
    }

    public async void JoinRoom()
    {
        if (isStartingGame) return;
        string roomName = GetRoomName();
        await StartGame(GameMode.Client,roomName);
    }

    private string GetRoomName()
    {
        if (roomNameInput == null) return "Sala";
        string roomName = roomNameInput.text;
        if (string.IsNullOrWhiteSpace(roomName)) return "Sala";
        return roomName.Trim();
    }

    private async Task StartGame(GameMode mode,string roomName)
    {
        if (runner == null)
        {
            FindRunner();
            if (runner == null)
            {
                Debug.LogError("OnlineLobbyManager: Runner nulo.");
                SetStatus("Error de red");
                return;
            }
        }
        if (isStartingGame) return;
        if (runner.IsRunning)
        {
            Debug.LogWarning("OnlineLobbyManager: " + "El Runner ya está ejecutándose.");
            SetStatus("Ya conectado");
            return;
        }
        isStartingGame = true;
        SetStatus("Conectando...");
        try
        {
            StartGameArgs args = new StartGameArgs { GameMode = mode,SessionName = roomName,Scene = SceneRef.FromIndex(SceneManager.GetActiveScene().buildIndex), PlayerCount = 2 };
            StartGameResult result = await runner.StartGame(args);
            if (result.Ok) SetStatus(mode == GameMode.Host ? "Esperando jugador..." : "Conectado");
            
            else
            {
                Debug.LogError("No se pudo iniciar la sesión: " +result.ShutdownReason);
                SetStatus("Error: " + result.ShutdownReason);
            }
        }
        catch (System.Exception exception)
        {
            Debug.LogException(exception);
            SetStatus("Error de conexión");
        }
        finally
        {
            isStartingGame = false;
        }
    }

    // =========================================================
    // PLAYER JOINED
    // =========================================================
    public void OnPlayerJoined(NetworkRunner runner,PlayerRef player)
    {
        Debug.Log($"Jugador conectado: {player.PlayerId}");
        if (runner.IsServer)
        {
            if (OnlinePlayerManager.Instance == null)
            {
                Debug.LogError("OnlineLobbyManager: " + "No existe OnlinePlayerManager.");
                return;
            }
            PlayerNetworkData existingData = OnlinePlayerManager.Instance.GetPlayerData(runner,player);
            if (existingData == null) OnlinePlayerManager.Instance.SpawnPlayerData(runner,player);
            else Debug.Log($"PlayerNetworkData ya existe para " + $"Player {player.PlayerId}.");
        }
        int playerCount = CountActivePlayers(runner);
        SetStatus($"Jugadores: {playerCount}/2");
        Debug.Log($"Jugadores conectados: {playerCount}");
        if (!runner.IsServer) return;
        if (playerCount < 2) return;
        if (isLoadingCharacterSelect) return;
        LoadCharacterSelect();
    }

    private int CountActivePlayers(NetworkRunner runner)
    {
        int count = 0;

        foreach (PlayerRef player in runner.ActivePlayers)
            count++;
        return count;
    }

    // =========================================================
    // CHARACTER SELECT
    // =========================================================
    private void LoadCharacterSelect()
    {
        if (runner == null) return;
        if (!runner.IsServer) return;
        if (isLoadingCharacterSelect) return;
        int sceneBuildIndex = FindSceneBuildIndex(characterSelectScene);

        if (sceneBuildIndex < 0)
        {
            Debug.LogError($"No se encontró la escena " + $"'{characterSelectScene}' " + "en Build Settings.");
            SetStatus("Error cargando selector");
            return;
        }
        isLoadingCharacterSelect = true;
        Debug.Log("Cargando selector de personajes: " +characterSelectScene);
        runner.LoadScene(SceneRef.FromIndex(sceneBuildIndex));
    }

    private int FindSceneBuildIndex(string sceneName)
    {
        for (int i = 0;i < SceneManager.sceneCountInBuildSettings;i++)
        {
            string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
            string currentSceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
            if (currentSceneName == sceneName) return i;
        }
        return -1;
    }

    // =========================================================
    // PLAYER LEFT
    // =========================================================
    public void OnPlayerLeft(NetworkRunner runner,PlayerRef player)
    {
        Debug.Log($"Jugador desconectado: " + $"{player.PlayerId}");
        if (runner.IsServer && OnlinePlayerManager.Instance != null) OnlinePlayerManager.Instance.RemovePlayerData(runner,player);
        int playerCount = CountActivePlayers(runner);
        SetStatus($"Jugadores: {playerCount}/2");
    }

    // =========================================================
    // STATUS
    // =========================================================
    private void SetStatus(string message)
    {
        if (statusText != null) statusText.text = message;
    }

    // =========================================================
    // NETWORK CALLBACKS
    // =========================================================
    public void OnInput(NetworkRunner runner,NetworkInput input) {}
    public void OnInputMissing(NetworkRunner runner,PlayerRef player,NetworkInput input){}
    public void OnShutdown(NetworkRunner runner,ShutdownReason shutdownReason)
    {
        isStartingGame = false;
        isLoadingCharacterSelect = false;
        SetStatus("Desconectado");
        Debug.Log($"Runner cerrado: {shutdownReason}");
    }
    public void OnConnectedToServer(NetworkRunner runner)
    {
        SetStatus("Conectado");
    }

    public void OnDisconnectedFromServer(NetworkRunner runner,NetDisconnectReason reason)
    {
        isStartingGame = false;
        isLoadingCharacterSelect = false;
        SetStatus("Desconectado");
        Debug.LogWarning($"Desconectado del servidor: {reason}");
    }
    public void OnConnectRequest(NetworkRunner runner,NetworkRunnerCallbackArgs.ConnectRequest request,byte[] token) {}

    public void OnConnectFailed(NetworkRunner runner,NetAddress remoteAddress,NetConnectFailedReason reason)
    {
        isStartingGame = false;
        SetStatus($"Error de conexión: {reason}");
        Debug.LogError($"Falló la conexión con " +$"{remoteAddress}: {reason}");
    }
    public void OnUserSimulationMessage(NetworkRunner runner,SimulationMessagePtr message) {}
    public void OnSessionListUpdated(NetworkRunner runner,List<SessionInfo> sessionList) {}
    public void OnCustomAuthenticationResponse(NetworkRunner runner,Dictionary<string, object> data) {}
    public void OnHostMigration(NetworkRunner runner,HostMigrationToken hostMigrationToken){}
    public void OnReliableDataReceived(NetworkRunner runner,PlayerRef player,ReliableKey key,System.ReadOnlySpan<byte> data){}
    public void OnReliableDataProgress(NetworkRunner runner,PlayerRef player,ReliableKey key,float progress){}
    public void OnSceneLoadDone(NetworkRunner runner){}
    public void OnSceneLoadStart(NetworkRunner runner){}
    public void OnObjectEnterAOI(NetworkRunner runner,NetworkObject obj,PlayerRef player){}
    public void OnObjectExitAOI(NetworkRunner runner,NetworkObject obj,PlayerRef player){}
}