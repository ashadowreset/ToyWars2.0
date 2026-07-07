using UnityEngine;

public class LethalBlock : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (collision.gameObject.TryGetComponent<Health>(out Health health))
                health.TakeDamage(1000f);
        }
    }
}
