using UnityEngine;

public class SwordWeapon : WeaponBase
{
    [Header("Espada")]
    public float attackRange     = 3.5f;
    public float knockbackForce  = 9f;
    public float damage          = 20f;

    void Awake()
    {
        weaponName = "Espada";
        cooldown   = 0.45f;
    }

    public override void Use(PlayerController user)
    {
        Vector3 center = transform.position + user.transform.forward * (attackRange * 0.5f);
        Collider[] hits = Physics.OverlapSphere(center, attackRange);

        foreach (var col in hits)
        {
            if (col.transform.IsChildOf(user.transform)) continue;

            Health h = col.GetComponentInParent<Health>();
            if (h == null) continue;
            if (h.gameObject == user.gameObject) continue;

            h.TakeDamage(damage * user.DamageMultiplier, user.transform.position);

            Rigidbody rb = h.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 dir = (h.transform.position - user.transform.position).normalized;
                dir.y = 0.25f;
                rb.AddForce(dir.normalized * knockbackForce * user.KnockbackMultiplier, ForceMode.Impulse);
            }
        }

        if (user.TryGetComponent<Rigidbody>(out Rigidbody userRb))
            userRb.AddForce(-user.transform.forward * 3f, ForceMode.Impulse);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
