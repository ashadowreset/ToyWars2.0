using System.Collections;
using Fusion;
using UnityEngine;

public class OnlineHealth : NetworkBehaviour
{
    // Evento de lógica oficial.
    // Solo debe dispararse desde State Authority.
    public static System.Action<OnlineHealth> OnPlayerDiedAuthority;

    // Evento visual/local.
    // Se dispara cuando cada cliente detecta IsDead en Render().
    public static System.Action<OnlineHealth> OnPlayerDiedVisual;

    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;

    [Networked]
    public float CurrentHealth { get; private set; }

    [Networked]
    public NetworkBool IsDead { get; private set; }

    public float MaxHealth => maxHealth;

    private Renderer[] renderers;

    private float previousHealth;
    private bool deathVisualEventInvoked;

    private Coroutine hitFlashCoroutine;

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
    }

    public override void Spawned()
    {
        if (Object.HasStateAuthority)
        {
            CurrentHealth = maxHealth;
            IsDead = false;
        }
        previousHealth = CurrentHealth;
        deathVisualEventInvoked = IsDead;
    }

    public override void Render()
    {
        // =========================
        // EFECTO VISUAL DE DAÑO
        // =========================

        if (CurrentHealth < previousHealth) PlayHitFlash();
        previousHealth = CurrentHealth;
        // =========================
        // EVENTO VISUAL DE MUERTE
        // =========================

        if (IsDead && !deathVisualEventInvoked)
        {
            deathVisualEventInvoked = true;
            Debug.Log($"{gameObject.name} detectó muerte sincronizada.");
            OnPlayerDiedVisual?.Invoke(this);
        }
    }

    public void TakeDamage(float amount)
    {
        // Solo State Authority modifica la vida.
        if (!Object.HasStateAuthority) return;
        if (IsDead) return;
        if (amount <= 0f) return;
        CurrentHealth = Mathf.Max(0f,CurrentHealth - amount);
        if (CurrentHealth <= 0f) Die();
    }

    private void Die()
    {
        if (!Object.HasStateAuthority) return;
        if (IsDead) return;
        IsDead = true;
        Debug.Log($"{gameObject.name} murió oficialmente en State Authority.");

        // La lógica crítica ocurre inmediatamente
        // en la autoridad.
        OnPlayerDiedAuthority?.Invoke(this);
    }

    public void RestoreHealth(float amount)
    {
        if (!Object.HasStateAuthority) return;
        if (IsDead) return;
        if (amount <= 0f) return;
        CurrentHealth = Mathf.Min(maxHealth,CurrentHealth + amount);
    }

    public void ResetHealth()
    {
        if (!Object.HasStateAuthority) return;
        CurrentHealth = maxHealth;
        IsDead = false;
    }

    private void PlayHitFlash()
    {
        if (!gameObject.activeInHierarchy) return;
        if (hitFlashCoroutine != null) StopCoroutine(hitFlashCoroutine);
        hitFlashCoroutine = StartCoroutine(HitFlash());
    }

    private IEnumerator HitFlash()
    {
        MaterialPropertyBlock mpb = new MaterialPropertyBlock();
        mpb.SetColor("_BaseColor", Color.red);
        mpb.SetColor("_Color", Color.red);
        foreach (Renderer renderer in renderers)
            if (renderer != null) renderer.SetPropertyBlock(mpb);
        yield return new WaitForSeconds(0.18f);
        foreach (Renderer renderer in renderers)
            if (renderer != null) renderer.SetPropertyBlock(null);
        hitFlashCoroutine = null;
    }
}