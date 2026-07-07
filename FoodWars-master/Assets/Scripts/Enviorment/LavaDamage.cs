using UnityEngine;

public class LavaDamage : MonoBehaviour
{
    public float damageAmount = 1000f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Health>(out Health playerHealth))
        {
            playerHealth.TakeDamage(damageAmount, transform.position);
        }
    }
}
