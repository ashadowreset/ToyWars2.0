using Fusion;
using UnityEngine;

public class OnlineRangedWeapon : OnlineRangedWeaponBase
{
    [Header("Posición en la mano")]
    public Vector3 handLocalPosition = new Vector3(0.4f, 0f, 0.6f);

    public Vector3 handLocalRotation = Vector3.zero;

    public Vector3 handLocalScale = Vector3.one;

    public override void Use(OnlinePlayerController user)
    {
        // Validación común definida
        // en OnlineRangedWeaponBase.
        if (!CanRequestFire(user)) return;
        Vector3 fireDirection = GetFireDirection(user);
        // El cliente únicamente solicita disparar.
        RPC_RequestFire(user.Object,fireDirection);
    }

    [Rpc(RpcSources.All,RpcTargets.StateAuthority)]
    private void RPC_RequestFire(NetworkObject userObject,Vector3 requestedDirection,RpcInfo info = default)
    {
        // =========================
        // VALIDACIÓN AUTORITATIVA
        // =========================

        if (!ValidateFireRequest(userObject,out OnlinePlayerController user)) return;
        

        // Verificar que el RPC realmente
        // venga del dueño del personaje.
        if (info.Source != userObject.InputAuthority)
        {
            Debug.LogWarning($"Disparo rechazado en {weaponName}: " +"el emisor del RPC no coincide " +"con InputAuthority.");
            return;
        }

        // =========================
        // DIRECCIÓN
        // =========================

        Vector3 fireDirection = requestedDirection;

        fireDirection.y = 0f;

        if (fireDirection.sqrMagnitude < 0.01f) fireDirection = GetFireDirection(user);
        fireDirection.Normalize();

        // =========================
        // POSICIÓN DE SPAWN
        // =========================
        Vector3 spawnPosition = GetSpawnPosition(user,fireDirection);

        // =========================
        // SPAWN DEL PROYECTIL
        // =========================
        SpawnNetworkProjectile(user,spawnPosition,fireDirection);
    }
}