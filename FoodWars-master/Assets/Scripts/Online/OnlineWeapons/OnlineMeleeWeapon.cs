using System.Collections.Generic;
using Fusion;
using UnityEngine;

public class OnlineMeleeWeapon : OnlineWeaponBase
{
    [Header("Stats")]
    public float damage = 20f;
    public float attackRange = 2.5f;
    public float knockbackForce = 10f;
    public float knockbackUp = 0.25f;

    [Header("Posición en la mano")]
    public Vector3 handLocalPosition =
        new Vector3(0.4f, 0f, 0.5f);

    public Vector3 handLocalRotation =
        Vector3.zero;

    public Vector3 handLocalScale =
        Vector3.one;

    [Header("Retroceso del atacante")]
    public float userRecoilForce = 2f;

    protected virtual void Awake()
    {
        if (string.IsNullOrEmpty(weaponName))
        {
            weaponName = gameObject.name;
        }

        if (cooldown <= 0f)
        {
            cooldown = 0.5f;
        }
    }

    public override void Use(OnlinePlayerController user)
    {
        if (user == null) return;
        if (user.Object == null) return;

        // Solo el jugador local dueño del personaje
        // puede solicitar el ataque.
        if (!user.Object.HasInputAuthority) return;

        RPC_RequestAttack(user.Object);
    }

    [Rpc(
        RpcSources.All,
        RpcTargets.StateAuthority)]
    private void RPC_RequestAttack(
        NetworkObject userObject,
        RpcInfo info = default)
    {
        if (userObject == null) return;

        OnlinePlayerController user =
            userObject.GetComponent<OnlinePlayerController>();

        if (user == null) return;

        // =========================
        // VALIDACIONES
        // =========================

        if (!IsEquipped) return;

        // El personaje debe pertenecer
        // al propietario registrado del arma.
        if (OwnerPlayer != userObject.InputAuthority)
        {
            return;
        }

        // El RPC debe venir realmente
        // del jugador dueño del personaje.
        if (info.Source != userObject.InputAuthority)
        {
            return;
        }

        // =========================
        // DIRECCIÓN AUTORITATIVA
        // =========================

        Vector3 direction =
            user.transform.forward;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f)
        {
            direction = Vector3.forward;
        }

        direction.Normalize();

        // =========================
        // ÁREA DE ATAQUE
        // =========================

        Vector3 origin =
            user.transform.position;

        Vector3 center =
            origin
            + direction * (attackRange * 0.5f)
            + Vector3.up * 0.9f;

        Collider[] hits =
            Physics.OverlapSphere(
                center,
                attackRange,
                ~0,
                QueryTriggerInteraction.Ignore);

        // Evita múltiples impactos sobre
        // un jugador con varios colliders.
        HashSet<OnlineHealth> damagedTargets =
            new HashSet<OnlineHealth>();

        foreach (Collider col in hits)
        {
            if (col == null) continue;

            // Ignorar colliders del atacante.
            if (col.transform.IsChildOf(user.transform))
            {
                continue;
            }

            OnlineHealth targetHealth =
                col.GetComponentInParent<OnlineHealth>();

            if (targetHealth == null) continue;

            // Nunca golpearse a sí mismo.
            if (targetHealth.gameObject == user.gameObject)
            {
                continue;
            }

            // Evitar daño duplicado.
            if (!damagedTargets.Add(targetHealth))
            {
                continue;
            }

            // =========================
            // DAÑO
            // =========================

            float finalDamage =
                damage * user.DamageMultiplier;

            targetHealth.TakeDamage(finalDamage);

            // =========================
            // KNOCKBACK
            // =========================

            Rigidbody targetRb =
                targetHealth.GetComponent<Rigidbody>();

            if (targetRb != null)
            {
                Vector3 knockbackDirection =
                    targetHealth.transform.position
                    - user.transform.position;

                knockbackDirection.y = 0f;

                if (knockbackDirection.sqrMagnitude < 0.01f)
                {
                    knockbackDirection = direction;
                }

                knockbackDirection.Normalize();

                knockbackDirection.y = knockbackUp;

                knockbackDirection.Normalize();

                float finalKnockback =
                    knockbackForce
                    * user.KnockbackMultiplier;

                targetRb.AddForce(
                    knockbackDirection * finalKnockback,
                    ForceMode.Impulse);
            }
        }

        // =========================
        // RECOIL DEL ATACANTE
        // =========================

        Rigidbody userRb =
            user.GetComponent<Rigidbody>();

        if (userRb != null)
        {
            userRb.AddForce(
                -direction * userRecoilForce,
                ForceMode.Impulse);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Vector3 direction =
            transform.forward;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f)
        {
            direction = Vector3.forward;
        }

        direction.Normalize();

        Vector3 center =
            transform.position
            + direction * (attackRange * 0.5f)
            + Vector3.up * 0.9f;

        Gizmos.DrawWireSphere(
            center,
            attackRange);
    }
}