using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RollingCrusher : MonoBehaviour
{
    [Header("Daño")]
    public float damage       = 35f;
    public float knockbackForce = 18f;
    public float lifetime     = 8f;

    private bool hitRecently  = false;
    private float hitCooldown = 0.4f;
    private float hitTimer    = 0f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        if (hitRecently)
        {
            hitTimer += Time.deltaTime;
            if (hitTimer >= hitCooldown)
            {
                hitRecently = false;
                hitTimer    = 0f;
            }
        }
    }

    void OnCollisionEnter(Collision col)
    {
        if (hitRecently) return;

        if (col.gameObject.CompareTag("Player"))
        {
            if (col.gameObject.TryGetComponent<Health>(out Health h))
            {
                h.TakeDamage(damage, transform.position);
                hitRecently = true;
            }

            if (col.gameObject.TryGetComponent<Rigidbody>(out Rigidbody rb))
            {
                Vector3 dir = (col.transform.position - transform.position).normalized;
                dir.y = 0.3f;
                rb.AddForce(dir.normalized * knockbackForce, ForceMode.Impulse);
            }
        }
    }
}
