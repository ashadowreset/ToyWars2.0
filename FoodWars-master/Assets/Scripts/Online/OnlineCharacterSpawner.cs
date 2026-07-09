using System.Collections.Generic;
using Fusion;
using UnityEngine;

public class OnlineCharacterSpawner : NetworkBehaviour
{
    [Header("Characters")]
    public NetworkPrefabRef[] characterPrefabs;

    [Header("Spawn Points")]
    public Transform player1Spawn;
    public Transform player2Spawn;

    private NetworkRunner runner;

    // Jugadores cuyo personaje ya fue creado.
    private readonly HashSet<PlayerRef> spawnedPlayers = new HashSet<PlayerRef>();
    private bool spawnCompleted;

    public override void Spawned()
    {
        runner = Runner;
        if (runner == null)
        {
            Debug.LogError("OnlineCharacterSpawner no tiene NetworkRunner.");
            return;
        }

        if (OnlinePlayerManager.Instance == null)
        {
            Debug.LogError("No existe OnlinePlayerManager.");
            return;
        }
        if (!runner.IsServer) return;
        Debug.Log("OnlineCharacterSpawner iniciado. " + "Esperando datos de jugadores...");
    }

    public override void FixedUpdateNetwork()
    {
        if (runner == null) return;
        if (!runner.IsServer) return;
        if (spawnCompleted) return;
        TrySpawnPlayers();
    }

    private void TrySpawnPlayers()
    {
        if (OnlinePlayerManager.Instance == null) return;
        int activePlayerCount = 0;
        int spawnedPlayerCount = 0;
        if (characterPrefabs == null ||characterPrefabs.Length == 0)
        {
            Debug.LogError("No hay Character Prefabs configurados.");
            spawnCompleted = true;
            return;
        }
        foreach (PlayerRef player in runner.ActivePlayers)
        {
            activePlayerCount++;
            // Ya fue creado anteriormente.
            if (spawnedPlayers.Contains(player))
            {
                spawnedPlayerCount++;
                continue;
            }
            PlayerNetworkData data = OnlinePlayerManager.Instance.GetPlayerData(runner,player);
            // Los datos todavía pueden estar replicándose.
            if (data == null) continue;
            if (data.CharacterIndex < 0 || data.CharacterIndex >= characterPrefabs.Length) continue;
            if (characterPrefabs[data.CharacterIndex] == default)
            {
                Debug.LogError($"El personaje {data.CharacterIndex} " + "no tiene NetworkPrefab asignado.");
                continue;
            }
            Transform spawnPoint = GetSpawnPoint(data.PlayerNumber);
            if (spawnPoint == null)
            {
                Debug.LogError($"No existe Spawn Point para " + $"PlayerNumber {data.PlayerNumber}.");
                continue;
            }
            SpawnPlayer(player,data,spawnPoint);
            if (spawnedPlayers.Contains(player)) spawnedPlayerCount++;
        }
        // Para tu juego actual esperamos exactamente 2 jugadores.
        if (activePlayerCount == 2 && spawnedPlayerCount == 2)
        {
            spawnCompleted = true;
            Debug.Log("Todos los personajes online fueron creados.");
        }
    }

    private void SpawnPlayer(PlayerRef player,PlayerNetworkData data,Transform spawnPoint)
    {
        if (spawnedPlayers.Contains(player)) return;
        NetworkPrefabRef selectedPrefab = characterPrefabs[data.CharacterIndex];
        NetworkObject obj = runner.Spawn( selectedPrefab,spawnPoint.position,spawnPoint.rotation,player);
        if (obj == null)
        {
            Debug.LogError($"No se pudo crear personaje para {player}.");
            return;
        }
        // Desde este momento PlayerObject representa
        // exclusivamente al personaje jugable.
        runner.SetPlayerObject(player,obj);
        SetupPlayer(obj.gameObject);
        spawnedPlayers.Add(player);
        Debug.Log($"Personaje creado para Player {player.PlayerId}. " + $"CharacterIndex: {data.CharacterIndex}. " + $"PlayerNumber: {data.PlayerNumber}.");
    }
    private Transform GetSpawnPoint(int playerNumber)
    {
        switch (playerNumber)
        {
            case 1:
                return player1Spawn;
            case 2:
                return player2Spawn;
            default:
                return null;
        }
    }
    private void SetupPlayer(GameObject playerObj)
    {
        if (playerObj == null) return;
        playerObj.transform.localScale = Vector3.one;
        if (playerObj.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.isKinematic = false;
            rb.useGravity = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        playerObj.tag = "Player";
        OnlinePlayerController controller = playerObj.GetComponent<OnlinePlayerController>();
        if (controller == null)
        {
            Debug.LogError($"{playerObj.name} no tiene OnlinePlayerController.");
            return;
        }
        controller.IsAIControlled = false;
    }
}