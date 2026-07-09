using Fusion;
using UnityEngine;

public abstract class OnlineRangedWeaponBase : OnlineWeaponBase
{
    [Header("Projectile Stats")]
    [SerializeField] protected float projectileDamage = 25f;
    [SerializeField] protected float projectileSpeed = 22f;
    [SerializeField] protected float pushForce = 12f;
    [SerializeField] protected float projectileLifetime = 5f;
    [SerializeField] protected float splashRadius = 0f;
    [SerializeField] protected bool useGravity = false;
    [SerializeField] protected float colliderRadius = 0.4f;

    [Header("Projectile")]
    [SerializeField] protected NetworkPrefabRef projectilePrefab;

    [Header("Muzzle")]
    [SerializeField] protected Transform muzzle;

    protected bool CanRequestFire(OnlinePlayerController user)
    {
        if (user == null) return false;

        if (user.Object == null) return false;

        if (!user.Object.HasInputAuthority) return false;

        if (Runner == null)
        {
            Debug.LogError($"{gameObject.name}: No existe un NetworkRunner válido.");

            return false;
        }

        return true;
    }

    protected Vector3 GetFireDirection(OnlinePlayerController user)
    {
        Vector3 direction = user.transform.forward;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.01f) direction = Vector3.forward;
        return direction.normalized;
    }

    protected Vector3 GetSpawnPosition(OnlinePlayerController user,Vector3 fireDirection)
    {
        if (muzzle != null) return muzzle.position;
        

        return user.transform.position + Vector3.up * 1.1f + fireDirection * 1.2f;
    }

    protected bool ValidateFireRequest(NetworkObject userObject,out OnlinePlayerController user)
    {
        user = null;

        if (!Object.HasStateAuthority) return false;

        if (userObject == null) return false;

        if (!Runner.TryGetPlayerObject(userObject.InputAuthority,out NetworkObject registeredPlayerObject)) return false;
        

        if (registeredPlayerObject != userObject) return false;

        user = userObject.GetComponent<OnlinePlayerController>();

        if (user == null) return false;

        if (!IsEquipped) return false;

        if (OwnerPlayer != userObject.InputAuthority) return false;

        return true;
    }

    protected OnlineProjectile SpawnNetworkProjectile(OnlinePlayerController user,Vector3 spawnPosition,Vector3 fireDirection)
    {
        if (!Object.HasStateAuthority) return null;

        if (projectilePrefab == default)
        {
            Debug.LogError($"{gameObject.name}: No hay projectilePrefab asignado.");

            return null;
        }

        Quaternion spawnRotation = Quaternion.LookRotation(fireDirection,Vector3.up);

        NetworkObject projectileObject = Runner.Spawn(projectilePrefab,spawnPosition,spawnRotation);

        if (projectileObject == null)
        {
            Debug.LogError($"{gameObject.name}: No se pudo crear el proyectil.");

            return null;
        }

        OnlineProjectile projectile = projectileObject.GetComponent<OnlineProjectile>();

        if (projectile == null)
        {
            Debug.LogError($"{projectileObject.name} no tiene OnlineProjectile.");
            Runner.Despawn(projectileObject);
            return null;
        }
        projectile.Launch(fireDirection,OwnerPlayer,projectileSpeed,projectileDamage * user.DamageMultiplier,pushForce * user.KnockbackMultiplier,projectileLifetime,splashRadius,useGravity,colliderRadius);
        return projectile;
    }
}