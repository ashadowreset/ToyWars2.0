using Fusion;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(NetworkObject))]
public class OnlineGameManager : NetworkBehaviour
{
    [Header("Game State")]

    [Networked]
    public NetworkBool GameEnded { get; private set; }

    [Networked]
    public PlayerRef WinnerPlayer { get; private set; }

    [Header("Lobby")]
    [SerializeField] private string lobbySceneName = "OnlineLobby";
    private bool returningToLobby;

    public override void Spawned()
    {
        // Solo State Authority necesita escuchar
        // la muerte oficial.
        if (Object.HasStateAuthority)
        {
            GameEnded = false;
            WinnerPlayer = PlayerRef.None;
            OnlineHealth.OnPlayerDiedAuthority += HandlePlayerDeath;
        }
    }
    public override void Despawned(NetworkRunner runner,bool hasState)
    {
        OnlineHealth.OnPlayerDiedAuthority -= HandlePlayerDeath;
    }
    private void HandlePlayerDeath(OnlineHealth deadPlayer)
    {
        if (!Object.HasStateAuthority) return;
        if (GameEnded) return;
        if (deadPlayer == null) return;
        NetworkObject deadNetworkObject = deadPlayer.Object;
        if (deadNetworkObject == null)
        {
            Debug.LogError($"{deadPlayer.name} no tiene NetworkObject.");
            return;
        }
        PlayerRef deadPlayerRef = deadNetworkObject.InputAuthority;
        PlayerRef winner = FindWinner(deadPlayerRef);
        if (winner == PlayerRef.None)
        {
            Debug.LogWarning("No se pudo determinar el ganador.");
            return;
        }
        EndGame(winner);
    }

    private PlayerRef FindWinner(PlayerRef deadPlayer)
    {
        foreach (PlayerRef player in Runner.ActivePlayers)
        {
            if (player == deadPlayer) continue;
            NetworkObject playerObject = Runner.GetPlayerObject(player);
            if (playerObject == null) continue;
            OnlineHealth health = playerObject.GetComponent<OnlineHealth>();
            if (health == null) continue;
            if (health.IsDead) continue;
            return player;
        }
        return PlayerRef.None;
    }

    private void EndGame(PlayerRef winner)
    {
        if (!Object.HasStateAuthority) return;
        if (GameEnded) return;
        GameEnded = true;
        WinnerPlayer = winner;
        LockAllPlayers();
        Debug.Log($"Partida terminada. Ganador: {winner}");
    }
    private void LockAllPlayers()
    {
        foreach (PlayerRef player in Runner.ActivePlayers)
        {
            NetworkObject playerObject = Runner.GetPlayerObject(player);
            if (playerObject == null) continue;
            OnlinePlayerController controller = playerObject.GetComponent<OnlinePlayerController>();
            if (controller == null) continue;
            controller.SetGameEndedLocked(true);
        }
    }
    public void RequestReturnToLobby()
    {
        if (Runner == null) return;
        if (!GameEnded) return;
        if (returningToLobby) return;
        if (Object.HasStateAuthority)
        {
            BeginReturnToLobby();
            return;
        }
        RPC_RequestReturnToLobby();
    }
    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    private void RPC_RequestReturnToLobby(RpcInfo info = default)
    {
        if (!GameEnded) return;
        if (returningToLobby) return;
        BeginReturnToLobby();
    }
    private async void BeginReturnToLobby()
    {
        if (!Object.HasStateAuthority) return;
        if (!GameEnded) return;
        if (returningToLobby) return;
        returningToLobby = true;
        Debug.Log("Cerrando sesión y regresando al lobby...");
        // Avisar primero a todos los clientes.
        RPC_ReturnClientsToLobby();
        // Dar un pequeño margen para que Fusion envíe el RPC
        // antes de apagar el Runner del host.
        await System.Threading.Tasks.Task.Delay(250);
        await ShutdownAndLoadLobby();
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RPC_ReturnClientsToLobby(RpcInfo info = default)
    {
        // El host ya ejecuta su propio flujo directamente.
        if (Object.HasStateAuthority) return;
        if (returningToLobby) return;
        returningToLobby = true;
        _ = ShutdownAndLoadLobby();
    }

    private async System.Threading.Tasks.Task ShutdownAndLoadLobby()
    {
        // Guardamos la referencia porque NetworkRunnerManager
        // puede destruir el Runner durante OnShutdown.
        NetworkRunner currentRunner = Runner;
        if (currentRunner != null && currentRunner.IsRunning) await currentRunner.Shutdown();
        int lobbyBuildIndex = FindSceneBuildIndex(lobbySceneName);

        if (lobbyBuildIndex < 0)
        {
            Debug.LogError($"No se encontró la escena '{lobbySceneName}' " + "en Build Settings.");
            return;
        }
        SceneManager.LoadScene(lobbyBuildIndex);
    }
    private int FindSceneBuildIndex(string sceneName)
    {
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
            string currentSceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
            if (currentSceneName == sceneName) return i;
        }
        return -1;
    }
}