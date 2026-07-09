using System.Collections.Generic;
using Fusion;
using Fusion.Sockets;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OnlineCharacterSelector : NetworkBehaviour, INetworkRunnerCallbacks
{
    [System.Serializable]
    public class CharacterEntry
    {
        public string characterName;
        public NetworkPrefabRef playerPrefab;
        public GameObject previewPrefab;
    }
    public static OnlineCharacterSelector Instance;
    [Header("Characters")]
    public CharacterEntry[] characters;
    [Header("UI")]
    public Button[] characterButtons;
    public TMP_Text statusText;
    public Button readyButton;
    [Header("Preview")]
    public Transform player1PreviewPoint;
    public Transform player2PreviewPoint;
    public TMP_Text player1Name;
    public TMP_Text player2Name;
    [Header("Online Levels")]
    public string[] onlineLevels;
    private GameObject player1Preview;
    private GameObject player2Preview;
    private int lastP1Character = -1;
    private int lastP2Character = -1;
    private NetworkRunner runner;
    private PlayerNetworkData myData;
    private bool sceneLoadStarted;
    private int lastReadyPlayers = -1;
    private int lastConnectedPlayers = -1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public override void Spawned()
    {
        runner = Runner;
        if (runner == null)
        {
            Debug.LogError("OnlineCharacterSelector no tiene NetworkRunner.");
            return;
        }
        runner.AddCallbacks(this);
        ConfigureCharacterButtons();
        FindLocalPlayerData();
        if (readyButton != null) readyButton.interactable = false;
        RefreshAllPreviews();
        RefreshReadyStatus();
    }

    private void OnDestroy()
    {
        if (runner != null) runner.RemoveCallbacks(this);
        if (Instance == this) Instance = null;
    }
    // =========================================================
    // CONFIGURACIÓN UI
    // =========================================================
    private void ConfigureCharacterButtons()
    {
        if (characterButtons == null) return;
        for (int i = 0; i < characterButtons.Length; i++)
        {
            if (characterButtons[i] == null) continue;
            int index = i;
            characterButtons[i].onClick.RemoveAllListeners();
            characterButtons[i].onClick.AddListener(() => SelectCharacter(index));
        }
    }
    // =========================================================
    // PLAYER DATA LOCAL
    // =========================================================
    private void FindLocalPlayerData()
    {
        if (runner == null) return;
        if (OnlinePlayerManager.Instance == null)
        {
            Debug.LogError("No existe OnlinePlayerManager.");
            return;
        }
        myData = OnlinePlayerManager.Instance.GetPlayerData(runner,runner.LocalPlayer);
        if (myData == null) Debug.LogWarning("Todavía no se encontró PlayerNetworkData local.");
    }
    // =========================================================
    // SELECCIÓN DE PERSONAJE
    // =========================================================
    private void SelectCharacter(int index)
    {
        if (runner == null) return;
        if (characters == null) return;
        if (index < 0 || index >= characters.Length)
        {
            Debug.LogWarning($"Índice de personaje inválido: {index}");
            return;
        }
        RPC_RequestCharacterSelection(index);
        if (statusText != null) statusText.text = "Seleccionado: " + characters[index].characterName;   
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    private void RPC_RequestCharacterSelection(int characterIndex,RpcInfo info = default)
    {
        if (OnlinePlayerManager.Instance == null) return;
        if (characters == null) return;
        if (characterIndex < 0 || characterIndex >= characters.Length) return;
        PlayerRef requestingPlayer = info.Source;
        if (requestingPlayer == PlayerRef.None)
        {
            Debug.LogWarning("No se pudo identificar al jugador que pidió seleccionar.");
            return;
        }
        PlayerNetworkData data =OnlinePlayerManager.Instance.GetPlayerData(Runner,requestingPlayer);
        if (data == null)
        {
            Debug.LogWarning($"No existe PlayerNetworkData para {requestingPlayer}.");
            return;
        }
        data.CharacterIndex = characterIndex;
        // Si cambia de personaje después de estar listo,
        // vuelve automáticamente a no listo.
        data.IsReady = false;
        Debug.Log($"{requestingPlayer} seleccionó personaje {characterIndex}.");
    }
    // =========================================================
    // READY
    // =========================================================
    public void Ready()
    {
        if (runner == null) return;
        if (myData == null) FindLocalPlayerData();
        if (myData == null)
        {
            Debug.LogWarning("No se puede marcar Ready: " + "PlayerNetworkData local todavía no está disponible.");
            return;
        }
        if (myData.CharacterIndex < 0) return;
        RPC_RequestReady();
        if (readyButton != null) readyButton.interactable = false;
        if (statusText != null) statusText.text = "Esperando al otro jugador...";
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    private void RPC_RequestReady(RpcInfo info = default)
    {
        if (OnlinePlayerManager.Instance == null) return;
        PlayerRef requestingPlayer = info.Source;
        if (requestingPlayer == PlayerRef.None)
        {
            Debug.LogWarning("No se pudo identificar al jugador que pidió Ready.");
            return;
        }
        PlayerNetworkData data =OnlinePlayerManager.Instance.GetPlayerData(Runner,requestingPlayer);
        if (data == null)
        {
            Debug.LogWarning($"No existe PlayerNetworkData para {requestingPlayer}.");
            return;
        }
        if (data.CharacterIndex < 0)
        {
            Debug.LogWarning($"{requestingPlayer} intentó ponerse Ready sin personaje.");
            return;
        }
        data.IsReady = true;
        Debug.Log($"{requestingPlayer} está listo.");
        CheckStartGame();
    }
    // =========================================================
    // PREVIEWS
    // =========================================================
    public void RefreshAllPreviews()
    {
        if (runner == null) runner = Runner;
        if (runner == null) return;
        if (OnlinePlayerManager.Instance == null) return;
        if (characters == null ||characters.Length == 0) return;
        foreach (PlayerRef player in runner.ActivePlayers)
        {
            PlayerNetworkData data = OnlinePlayerManager.Instance.GetPlayerData(runner,player);
            if (data == null) continue;
            if (data.CharacterIndex < 0 || data.CharacterIndex >= characters.Length) continue;
            if (data.PlayerNumber == 1)
            {
                if (lastP1Character == data.CharacterIndex) continue;
                lastP1Character = data.CharacterIndex;
                UpdatePreview(ref player1Preview,player1PreviewPoint,player1Name,data.CharacterIndex);
            }
            else if (data.PlayerNumber == 2)
            {
                if (lastP2Character == data.CharacterIndex) continue;
                lastP2Character = data.CharacterIndex;
                UpdatePreview(ref player2Preview,player2PreviewPoint,player2Name,data.CharacterIndex);
            }
        }
    }
    private void UpdatePreview(ref GameObject currentPreview,Transform previewPoint,TMP_Text nameText,int characterIndex)
    {
        if (previewPoint == null)
        {
            Debug.LogWarning("Falta asignar un Preview Point.");
            return;
        }
        if (characters == null) return;
        if (characterIndex < 0 || characterIndex >= characters.Length) return;
        GameObject previewPrefab = characters[characterIndex].previewPrefab;
        if (previewPrefab == null)
        {
            Debug.LogWarning($"El personaje {characterIndex} no tiene previewPrefab.");
            return;
        }
        if (currentPreview != null) Destroy(currentPreview);
        currentPreview = Instantiate(previewPrefab,previewPoint);
        currentPreview.transform.localPosition = Vector3.zero;
        currentPreview.transform.localRotation = Quaternion.identity;
        RemoveGameplayComponents(currentPreview);
        if (nameText != null) nameText.text = characters[characterIndex].characterName;
    }

    private void RemoveGameplayComponents(GameObject previewObject)
    {
        if (previewObject == null) return;
        OnlinePlayerController onlineController = previewObject.GetComponent<OnlinePlayerController>();
        if (onlineController != null) Destroy(onlineController);
        PlayerController offlineController = previewObject.GetComponent<PlayerController>();
        if (offlineController != null) Destroy(offlineController);
        NetworkObject networkObject = previewObject.GetComponent<NetworkObject>();
        if (networkObject != null) Destroy(networkObject);
        Rigidbody previewRb = previewObject.GetComponent<Rigidbody>();

        if (previewRb != null)
        {
            previewRb.isKinematic = true;
            previewRb.useGravity = false;
            previewRb.linearVelocity = Vector3.zero;
            previewRb.angularVelocity = Vector3.zero;
        }
        Collider[] colliders = previewObject.GetComponentsInChildren<Collider>();
        foreach (Collider col in colliders)
            if (col != null) col.enabled = false;
    }
    // =========================================================
    // ESTADO READY
    // =========================================================
    public void RefreshReadyStatus()
    {
        if (runner == null) runner = Runner;
        if (runner == null) return;
        if (OnlinePlayerManager.Instance == null) return;
        int connectedPlayers = 0;
        int readyPlayers = 0;
        foreach (PlayerRef player in runner.ActivePlayers)
        {
            connectedPlayers++;
            PlayerNetworkData data = OnlinePlayerManager.Instance.GetPlayerData(runner,player);
            if (data != null && data.IsReady) readyPlayers++;
        }
        if (statusText != null) statusText.text = $"Jugadores listos: {readyPlayers}/{connectedPlayers}";
    }
    // =========================================================
    // INICIO DE PARTIDA
    // =========================================================
    private void CheckStartGame()
    {
        if (!Object.HasStateAuthority) return;
        if (sceneLoadStarted) return;
        if (OnlinePlayerManager.Instance == null) return;
        int connectedPlayers = 0;
        int readyPlayers = 0;
        foreach (PlayerRef player in Runner.ActivePlayers)
        {
            connectedPlayers++;
            PlayerNetworkData data =OnlinePlayerManager.Instance.GetPlayerData(Runner,player);
            if (data != null && data.IsReady) readyPlayers++;
        }
        // El juego comienza únicamente con 2 jugadores.
        if (connectedPlayers != 2) return;
        if (readyPlayers != 2) return;
        LoadRandomOnlineLevel();
    }
    private void LoadRandomOnlineLevel()
    {
        if (!Object.HasStateAuthority) return;
        if (sceneLoadStarted) return;
        if (onlineLevels == null || onlineLevels.Length == 0)
        {
            Debug.LogError("No hay niveles online configurados.");
            return;
        }
        int randomIndex = Random.Range(0, onlineLevels.Length);
        string selectedLevel = onlineLevels[randomIndex];
        int buildIndex = GetSceneBuildIndex(selectedLevel);
        if (buildIndex < 0)
        {
            Debug.LogError($"No se encontró la escena '{selectedLevel}' " + "en Build Settings.");
            return;
        }
        sceneLoadStarted = true;
        Debug.Log($"Mapa online elegido: {selectedLevel}");
        Runner.LoadScene(SceneRef.FromIndex(buildIndex));
    }

    private int GetSceneBuildIndex(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName)) return -1;
        int sceneCount = SceneManager.sceneCountInBuildSettings;
        for (int i = 0; i < sceneCount; i++)
        {
            string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
            string buildSceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
            if (buildSceneName == sceneName) return i;
        }
        return -1;
    }
    public override void Render()
    {
        RefreshAllPreviews();
        int connectedPlayers = 0;
        int readyPlayers = 0;
        if (Runner != null && OnlinePlayerManager.Instance != null)
        {
            foreach (PlayerRef player in Runner.ActivePlayers)
            {
                connectedPlayers++;
                PlayerNetworkData data = OnlinePlayerManager.Instance.GetPlayerData(Runner,player);
                if (data != null && data.IsReady) readyPlayers++;
            }
        }
        if (connectedPlayers != lastConnectedPlayers || readyPlayers != lastReadyPlayers)
        {
            lastConnectedPlayers = connectedPlayers;
            lastReadyPlayers = readyPlayers;
            RefreshReadyStatus();
        }
        if (myData == null) FindLocalPlayerData();
        if (readyButton != null && myData != null)
        {
            readyButton.interactable = myData.CharacterIndex >= 0 && !myData.IsReady && !sceneLoadStarted;
        }
    }
    // =========================================================
    // CALLBACKS FUSION
    // =========================================================
    public void OnPlayerJoined(NetworkRunner runner,PlayerRef player)
    {
        FindLocalPlayerData();
        RefreshAllPreviews();
        RefreshReadyStatus();
    }
    public void OnPlayerLeft(NetworkRunner runner,PlayerRef player)
    {
        RefreshReadyStatus();
    }
    public void OnSceneLoadDone(NetworkRunner runner){}
    public void OnSceneLoadStart(NetworkRunner runner){}
    public void OnInput(NetworkRunner runner,NetworkInput input){}
    public void OnInputMissing(NetworkRunner runner,PlayerRef player,NetworkInput input){}
    public void OnShutdown(NetworkRunner runner,ShutdownReason shutdownReason){}
    public void OnConnectedToServer(NetworkRunner runner){}
    public void OnDisconnectedFromServer(NetworkRunner runner,NetDisconnectReason reason){}
    public void OnConnectRequest(NetworkRunner runner,NetworkRunnerCallbackArgs.ConnectRequest request,byte[] token){}
    public void OnConnectFailed(NetworkRunner runner,NetAddress remoteAddress,NetConnectFailedReason reason){}
    public void OnUserSimulationMessage(NetworkRunner runner,SimulationMessagePtr message){}
    public void OnSessionListUpdated(NetworkRunner runner,List<SessionInfo> sessionList){}
    public void OnCustomAuthenticationResponse(NetworkRunner runner,Dictionary<string, object> data){}
    public void OnHostMigration(NetworkRunner runner,HostMigrationToken hostMigrationToken){}
    public void OnReliableDataReceived(NetworkRunner runner,PlayerRef player,ReliableKey key,System.ReadOnlySpan<byte> data){}
    public void OnReliableDataProgress(NetworkRunner runner,PlayerRef player,ReliableKey key,float progress){}
    public void OnObjectEnterAOI(NetworkRunner runner,NetworkObject obj,PlayerRef player){}
    public void OnObjectExitAOI(NetworkRunner runner,NetworkObject obj,PlayerRef player){}
}