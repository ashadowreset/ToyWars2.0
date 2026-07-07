using UnityEngine;

public class MeleeWeapon : WeaponBase
{
    [Header("Stats")]
    public float damage         = 20f;
    public float attackRange    = 2.5f;
    public float knockbackForce = 10f;
    public float knockbackUp    = 0.25f;

    [Header("Posición en la mano")]
    public Vector3 handLocalPosition = new Vector3(0.4f, 0f, 0.5f);
    public Vector3 handLocalRotation = Vector3.zero;
    public Vector3 handLocalScale    = Vector3.one;

    void Awake()
    {
        if (string.IsNullOrEmpty(weaponName))
            weaponName = gameObject.name;
        if (cooldown <= 0f) cooldown = 0.5f;
    }

    public override void Use(PlayerController user)
    {
        Vector3 center = user.transform.position
                         + user.transform.forward * (attackRange * 0.5f)
                         + Vector3.up * 0.9f;

        Collider[] hits = Physics.OverlapSphere(center, attackRange);

        foreach (var col in hits)
        {
            if (col.transform.IsChildOf(user.transform)) continue;

            Health h = col.GetComponentInParent<Health>();
            if (h == null || h.gameObject == user.gameObject) continue;

            h.TakeDamage(damage * user.DamageMultiplier, user.transform.position);

            Rigidbody rb = h.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 dir = (h.transform.position - user.transform.position).normalized;
                dir.y = knockbackUp;
                rb.AddForce(dir.normalized * knockbackForce * user.KnockbackMultiplier,
                            ForceMode.Impulse);
            }
        }

        if (user.TryGetComponent<Rigidbody>(out var userRb))
            userRb.AddForce(-user.transform.forward * 2f, ForceMode.Impulse);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(
            transform.position + transform.forward * (attackRange * 0.5f),
            attackRange);
    }
}
