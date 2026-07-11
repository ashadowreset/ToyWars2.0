using System.Collections.Generic;
using Fusion;
using UnityEngine;

public class OnlineCharacterSpawner : NetworkBehaviour
{
    [Header("Characters")]
    [SerializeField] private NetworkPrefabRef[] characterPrefabs;

    [Header("Spawn Points")]
    [SerializeField]
    private Transform player1Spawn;
    [SerializeField]
    private Transform player2Spawn;
    private readonly HashSet<PlayerRef> spawnedPlayers = new();
    private int player1CharacterIndex = -1;
    private int player2CharacterIndex = -1;
    private bool charactersSelected;
    private bool spawnFinished;

    public override void Spawned()
    {
        if (!Object.HasStateAuthority)
            return;

        ValidateConfiguration();

        Debug.Log(
            $"[SPAWNER] Spawner activo | " +
            $"Scene: {gameObject.scene.name} | " +
            $"Position: {transform.position}"
        );

        if (player1Spawn != null)
        {
            Debug.Log(
                $"[SPAWNER] Player 1 Spawn | " +
                $"World Position: {player1Spawn.position} | " +
                $"Local Position: {player1Spawn.localPosition}"
            );
        }

        if (player2Spawn != null)
        {
            Debug.Log(
                $"[SPAWNER] Player 2 Spawn | " +
                $"World Position: {player2Spawn.position} | " +
                $"Local Position: {player2Spawn.localPosition}"
            );
        }
    }

    public override void FixedUpdateNetwork()
    {
        if (!Object.HasStateAuthority)
            return;

        if (spawnFinished)
            return;

        if (!ValidateConfiguration())
            return;

        SelectCharactersIfNeeded();

        foreach (PlayerRef player in Runner.ActivePlayers)
        {
            if (spawnedPlayers.Contains(player))
                continue;

            int slot = spawnedPlayers.Count;

            if (slot >= 2)
                break;

            SpawnPlayer(player, slot);
        }

        if (spawnedPlayers.Count >= 2)
        {
            spawnFinished = true;

            Debug.Log(
                "[SPAWNER] Todos los jugadores fueron creados."
            );
        }
    }

    private bool ValidateConfiguration()
    {
        if (characterPrefabs == null ||
            characterPrefabs.Length < 2)
        {
            Debug.LogError(
                "[SPAWNER] Se necesitan al menos 2 Character Prefabs."
            );

            return false;
        }

        if (player1Spawn == null)
        {
            Debug.LogError(
                "[SPAWNER] Player 1 Spawn no está asignado."
            );

            return false;
        }

        if (player2Spawn == null)
        {
            Debug.LogError(
                "[SPAWNER] Player 2 Spawn no está asignado."
            );

            return false;
        }

        return true;
    }

    private void SelectCharactersIfNeeded()
    {
        if (charactersSelected)
            return;

        player1CharacterIndex =
            Random.Range(0, characterPrefabs.Length);

        do
        {
            player2CharacterIndex =
                Random.Range(0, characterPrefabs.Length);
        }
        while (
            player2CharacterIndex == player1CharacterIndex &&
            characterPrefabs.Length > 1
        );

        charactersSelected = true;

        Debug.Log(
            $"[SPAWNER] Personajes elegidos | " +
            $"P1: {player1CharacterIndex} | " +
            $"P2: {player2CharacterIndex}"
        );
    }

    private void SpawnPlayer(PlayerRef player, int slot)
    {
        bool isPlayerOne = slot == 0;

        int selectedIndex = isPlayerOne
            ? player1CharacterIndex
            : player2CharacterIndex;

        Transform spawnPoint = isPlayerOne
            ? player1Spawn
            : player2Spawn;

        NetworkPrefabRef prefab =
            characterPrefabs[selectedIndex];

        Vector3 spawnPosition = spawnPoint.position;
        Quaternion spawnRotation = spawnPoint.rotation;

        Debug.Log(
            $"[SPAWNER] Creando Player {player.PlayerId} | " +
            $"Slot: {slot + 1} | " +
            $"Character: {selectedIndex} | " +
            $"Spawn: {spawnPoint.name} | " +
            $"Position: {spawnPosition}"
        );

        NetworkObject obj = Runner.Spawn(
            prefab,
            spawnPosition,
            spawnRotation,
            player
        );

        if (obj == null)
        {
            Debug.LogError(
                $"[SPAWNER] No se pudo crear Player {player.PlayerId}"
            );

            return;
        }

        Debug.Log(
            $"[SPAWNER] Player creado | " +
            $"Nombre: {obj.name} | " +
            $"Posición solicitada: {spawnPosition} | " +
            $"Posición real: {obj.transform.position}"
        );

        Runner.SetPlayerObject(player, obj);

        SetupPlayer(obj.gameObject);

        spawnedPlayers.Add(player);
    }

    private void SetupPlayer(GameObject playerObj)
    {
        playerObj.tag = "Player";

        if (playerObj.TryGetComponent(out Rigidbody rb))
        {
            rb.isKinematic = false;
            rb.useGravity = true;

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        if (playerObj.TryGetComponent(
            out OnlinePlayerController controller))
        {
            controller.IsAIControlled = false;
        }
    }
}