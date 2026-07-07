using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(SphereCollider))]
public class Projectile : MonoBehaviour
{
    public float speed          = 25f;
    public float pushForce      = 12f;
    public float damage         = 20f;
    public float lifetime       = 4f;
    public float splashRadius   = 0f;
    public bool  useGravity     = false;
    public float colliderRadius = 0.4f;
    public GameObject owner;

    private Rigidbody     rb;
    private bool          hit = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity             = useGravity;
        rb.isKinematic            = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation          = RigidbodyInterpolation.Interpolate;

        var col = GetComponent<SphereCollider>();
        col.isTrigger = true;
        col.radius    = colliderRadius;
    }

    public void Launch(Vector3 direction)
    {
        rb.useGravity = useGravity;
        var col = GetComponent<SphereCollider>();
        if (col != null) col.radius = colliderRadius;

        rb.linearVelocity = direction.normalized * speed;
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (hit) return;
        if (owner != null && other.transform.IsChildOf(owner.transform)) return;
        if (owner != null && other.gameObject == owner) return;

        hit = true;

        if (splashRadius > 0f)
            DoSplash();
        else
            HitSingle(other);

        Destroy(gameObject);
    }

    void HitSingle(Collider other)
    {
        Health h = other.GetComponentInParent<Health>();
        if (h != null)
        {
            h.TakeDamage(damage, transform.position);
            Rigidbody targetRb = h.GetComponent<Rigidbody>();
            if (targetRb != null)
            {
                Vector3 push = rb.linearVelocity.normalized;
                push.y = 0.2f;
                targetRb.AddForce(push.normalized * pushForce, ForceMode.Impulse);
            }
        }
    }

    void DoSplash()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, splashRadius);
        foreach (var col in hits)
        {
            if (owner != null && col.transform.IsChildOf(owner.transform)) continue;
            if (owner != null && col.gameObject == owner) continue;

            Health h = col.GetComponentInParent<Health>();
            if (h == null) continue;

            float dist    = Vector3.Distance(transform.position, h.transform.position);
            float falloff = 1f - Mathf.Clamp01(dist / splashRadius);
            float finalDmg = Mathf.Max(damage * falloff, damage * 0.2f);

            h.TakeDamage(finalDmg, transform.position);

            Rigidbody targetRb = h.GetComponent<Rigidbody>();
            if (targetRb != null)
            {
                Vector3 dir = (h.transform.position - transform.position).normalized;
                dir.y = Mathf.Max(dir.y, 0.3f);
                targetRb.AddForce(dir.normalized * pushForce * falloff, ForceMode.Impulse);
            }
        }
    }
}
