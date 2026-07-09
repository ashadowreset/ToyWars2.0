using System.Collections.Generic;
using Fusion;
using UnityEngine;

public class OnlinePlayerManager : MonoBehaviour
{
    public static OnlinePlayerManager Instance;

    [Header("Player Network Data Prefab")]
    [SerializeField]
    private NetworkObject playerNetworkDataPrefab;
    private readonly Dictionary<PlayerRef, PlayerNetworkData> playerDataRegistry = new Dictionary<PlayerRef, PlayerNetworkData>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    // =========================================================
    // CREAR PLAYER DATA
    // =========================================================
    public void SpawnPlayerData(NetworkRunner runner,PlayerRef player)
    {
        if (runner == null)
        {
            Debug.LogError("SpawnPlayerData recibió un Runner nulo.");
            return;
        }
        if (!runner.IsServer) return;
        if (playerNetworkDataPrefab == null)
        {
            Debug.LogError("No hay PlayerNetworkData prefab asignado.");
            return;
        }
        // Evitar duplicados para el mismo jugador.
        PlayerNetworkData existingData = GetPlayerData(runner, player);
        if (existingData != null)
        {
            Debug.LogWarning($"Ya existe PlayerNetworkData para {player}.");
            return;
        }
        // Buscar un número libre ANTES de hacer Spawn.
        int playerNumber = GetNextAvailablePlayerNumber(runner);
        if (playerNumber < 1)
        {
            Debug.LogError($"No hay un PlayerNumber disponible para {player}. " + "El juego admite únicamente 2 jugadores.");
            return;
        }
        // Crear PlayerNetworkData con Input Authority
        // del jugador correspondiente.
        NetworkObject obj = runner.Spawn(playerNetworkDataPrefab,Vector3.zero,Quaternion.identity,player);
        if (obj == null)
        {
            Debug.LogError($"No se pudo crear PlayerNetworkData para {player}.");
            return;
        }
        PlayerNetworkData data = obj.GetComponent<PlayerNetworkData>();
        if (data == null)
        {
            Debug.LogError($"{obj.name} no tiene PlayerNetworkData.");
            runner.Despawn(obj);
            return;
        }
        // Solo State Authority asigna datos Networked.
        if (!data.Object.HasStateAuthority)
        {
            Debug.LogError($"No hay State Authority para configurar " + $"PlayerNetworkData de {player}.");
            runner.Despawn(obj);
            return;
        }
        // Asignar el slot libre encontrado.
        data.PlayerNumber = playerNumber;
        data.CharacterIndex = -1;
        data.IsReady = false;
        data.SelectedLevel = -1;
        data.SceneLoaded = false;
        data.Wins = 0;
        // Registrar inmediatamente en el servidor.
        RegisterPlayerData(player,data);
        Debug.Log($"PlayerData creado para Player {player.PlayerId}. " + $"Número asignado: {data.PlayerNumber}");
    }
    private int GetNextAvailablePlayerNumber(NetworkRunner runner)
    {
        if (runner == null) return -1;
        bool player1Used = false;
        bool player2Used = false;
        PlayerNetworkData[] allData = FindObjectsByType<PlayerNetworkData>(FindObjectsSortMode.None);
        foreach (PlayerNetworkData data in allData)
        {
            if (data == null) continue;
            if (data.Object == null) continue;
            // Ignorar datos pertenecientes a otro Runner
            // o a una sesión anterior.
            if (data.Runner != runner) continue;
            if (data.PlayerNumber == 1) player1Used = true;
            else if (data.PlayerNumber == 2) player2Used = true;
        }
        if (!player1Used) return 1;
        if (!player2Used) return 2;
        return -1;
    }
    // =========================================================
    // REGISTRAR PLAYER DATA
    // =========================================================
    public void RegisterPlayerData(PlayerRef player,PlayerNetworkData data)
    {
        if (data == null) return;
        playerDataRegistry[player] = data;
    }
    // =========================================================
    // OBTENER PLAYER DATA
    // =========================================================
    public PlayerNetworkData GetPlayerData(NetworkRunner runner,PlayerRef player)
    {
        if (runner == null) return null;

        // Primero buscar en el registro local.
        if (playerDataRegistry.TryGetValue(player,out PlayerNetworkData cachedData))
        {
            if (cachedData != null && cachedData.Object != null && cachedData.Runner == runner && cachedData.Object.InputAuthority == player) return cachedData;
            // La referencia cacheada pertenece a una sesión vieja,
            // fue destruida o ya no corresponde al jugador.
            playerDataRegistry.Remove(player);
        }
        // Buscar únicamente PlayerNetworkData
        // pertenecientes al Runner actual.
        PlayerNetworkData[] allData = FindObjectsByType<PlayerNetworkData>(FindObjectsSortMode.None);
        foreach (PlayerNetworkData data in allData)
        {
            if (data == null) continue;
            if (data.Object == null) continue;
            if (data.Runner != runner) continue;
            if (data.Object.InputAuthority != player) continue;
            RegisterPlayerData(player, data);
            return data;
        }
        return null;
    }
    // =========================================================
    // ELIMINAR PLAYER DATA
    // =========================================================
    public void RemovePlayerData(NetworkRunner runner,PlayerRef player)
    {
        PlayerNetworkData data = GetPlayerData(runner, player);
        playerDataRegistry.Remove(player);
        if (data == null) return;
        if (runner == null) return;
        if (!runner.IsServer) return;
        if (data.Object == null) return;
        runner.Despawn(data.Object);
    }
    // =========================================================
    // LIMPIAR REGISTRO
    // =========================================================
    public void ClearRegistry()
    {
        playerDataRegistry.Clear();
    }
    public void UnregisterPlayerData(PlayerRef player,PlayerNetworkData expectedData = null)
    {
        if (!playerDataRegistry.TryGetValue(player,out PlayerNetworkData registeredData)) return;
        // Evita que una instancia vieja elimine accidentalmente
        // una instancia nueva registrada para el mismo jugador.
        if (expectedData != null && registeredData != expectedData) return;
        playerDataRegistry.Remove(player);
        Debug.Log($"PlayerNetworkData eliminado del registro local. " + $"Player: {player.PlayerId}");
    }
}