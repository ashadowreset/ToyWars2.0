using System.Collections;
using UnityEngine;

public class Health : MonoBehaviour
{
    public static System.Action<Health> OnPlayerDied;

    public float maxHealth    = 100f;
    public float currentHealth;
    private bool isDead       = false;

    private Renderer[] renderers;

    void Awake()
    {
        currentHealth = maxHealth;
        isDead        = false;
        renderers     = GetComponentsInChildren<Renderer>();
    }

    public void TakeDamage(float amount, Vector3 attackerPosition = default)
    {
        if (isDead) return;

        currentHealth -= amount;
        if (currentHealth < 0) currentHealth = 0;

        StopAllCoroutines();
        StartCoroutine(HitFlash());

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            Vector3 knockDir = attackerPosition != default
                ? (transform.position - attackerPosition).normalized
                : -transform.forward;
            knockDir.y = 0.3f;
            rb.AddForce(knockDir.normalized * 5f + Vector3.up * 2f, ForceMode.Impulse);
        }

        if (currentHealth <= 0)
            Die();
    }

    IEnumerator HitFlash()
    {
        var mpb = new MaterialPropertyBlock();
        mpb.SetColor("_BaseColor", Color.red);
        mpb.SetColor("_Color",     Color.red);

        foreach (var r in renderers)
            if (r != null) r.SetPropertyBlock(mpb);

        yield return new WaitForSeconds(0.18f);

        foreach (var r in renderers)
            if (r != null) r.SetPropertyBlock(null);
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;

        Debug.Log(gameObject.name + " murió");

        OnPlayerDied?.Invoke(this);

        gameObject.SetActive(false);
    }
}
