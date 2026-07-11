using System.Collections.Generic;
using Fusion;
using UnityEngine;

public class OnlineWeaponSpawner : NetworkBehaviour
{
    [Header("Weapon Prefabs")]
    public NetworkPrefabRef[] weaponPrefabs;

    [Header("Spawn Points")]
    public Transform[] spawnPoints;

    [Header("Spawn Settings")]
    public int maxWeapons = 2;
    public float initialDelay = 2f;

    private readonly List<NetworkObject> activeWeapons = new List<NetworkObject>();
    private TickTimer spawnTimer;
    private bool weaponsSpawned;

    public override void Spawned()
    {
        if (!Object.HasStateAuthority) return;
        spawnTimer = TickTimer.CreateFromSeconds(Runner,initialDelay);
    }

    public override void FixedUpdateNetwork()
    {
        if (!Object.HasStateAuthority) return;
        if (weaponsSpawned) return;
        if (!spawnTimer.ExpiredOrNotRunning(Runner)) return;
        while (activeWeapons.Count < maxWeapons)
            SpawnWeapon();
        weaponsSpawned = true;
    }

    private void SpawnWeapon()
    {
        if (weaponPrefabs.Length == 0) return;
        if (spawnPoints.Length == 0) return;
        int prefabIndex = Random.Range(0,weaponPrefabs.Length);
        int pointIndex = Random.Range(0,spawnPoints.Length);
        Transform point = spawnPoints[pointIndex];
        NetworkObject weapon = Runner.Spawn(weaponPrefabs[prefabIndex],point.position,Quaternion.Euler(0,Random.Range(0f, 360f),0));
        if (weapon == null) return;
        activeWeapons.Add(weapon);
    }
}