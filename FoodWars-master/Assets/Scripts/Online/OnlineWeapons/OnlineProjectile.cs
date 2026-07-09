using Fusion;
using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(SphereCollider))]
public class OnlineProjectile : NetworkBehaviour
{
    [Header("Runtime Projectile Stats")]
    [Networked]
    private float RuntimeSpeed { get; set; }

    [Networked]
    private float RuntimeDamage { get; set; }

    [Networked]
    private float RuntimePushForce { get; set; }

    [Networked]
    private float RuntimeSplashRadius { get; set; }

    [Networked]
    private float RuntimeColliderRadius { get; set; }

    [Networked]
    private NetworkBool RuntimeUseGravity { get; set; }

    [Networked]
    private TickTimer LifeTimer { get; set; }

    [Networked]
    private NetworkBool HasHit { get; set; }

    [Networked]
    private Vector3 MoveDirection { get; set; }

    [Networked]
    private PlayerRef OwnerPlayer { get; set; }

    private Rigidbody rb;
    private SphereCollider sphereCollider;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        sphereCollider = GetComponent<SphereCollider>();
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        sphereCollider.isTrigger = true;
    }

    public override void Spawned()
    {
        if (rb == null) rb = GetComponent<Rigidbody>();
        if (sphereCollider == null) sphereCollider = GetComponent<SphereCollider>();
        rb.isKinematic = false;
        // No inicializamos aquí LifeTimer.
        // Launch() recibe los valores reales del arma.
    }

    public void Launch(Vector3 direction,PlayerRef ownerPlayer,float newSpeed,float newDamage,float newPushForce,float newLifetime,float newSplashRadius,bool newUseGravity,float newColliderRadius)
    {
        if (!Object.HasStateAuthority) return;
        // =========================
        // VALIDACIÓN
        // =========================
        if (direction.sqrMagnitude < 0.01f) direction = transform.forward;
        if (direction.sqrMagnitude < 0.01f) direction = Vector3.forward;
        // =========================
        // DATOS NETWORKED
        // =========================

        MoveDirection = direction.normalized;
        OwnerPlayer = ownerPlayer;
        RuntimeSpeed = Mathf.Max(0f, newSpeed);
        RuntimeDamage = Mathf.Max(0f, newDamage);
        RuntimePushForce = Mathf.Max(0f, newPushForce);
        RuntimeSplashRadius = Mathf.Max(0f, newSplashRadius);
        RuntimeColliderRadius = Mathf.Max(0.01f, newColliderRadius);
        RuntimeUseGravity = newUseGravity;
        HasHit = false;
        // =========================
        // CONFIGURACIÓN FÍSICA
        // =========================
        rb.useGravity = RuntimeUseGravity;
        sphereCollider.radius = RuntimeColliderRadius;
        rb.linearVelocity = MoveDirection * RuntimeSpeed;
        // =========================
        // VIDA DEL PROYECTIL
        // =========================
        LifeTimer = TickTimer.CreateFromSeconds(Runner,Mathf.Max(0.01f, newLifetime));
    }

    public override void FixedUpdateNetwork()
    {
        if (!Object.HasStateAuthority) return;

        // =========================
        // LIFETIME
        // =========================

        if (LifeTimer.Expired(Runner))
        {
            Runner.Despawn(Object);
            return;
        }

        // =========================
        // MOVIMIENTO
        // =========================
        if (!RuntimeUseGravity) rb.linearVelocity = MoveDirection * RuntimeSpeed;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!Object.HasStateAuthority) return;
        if (HasHit) return;
        if (other == null) return;

        // =========================
        // IGNORAR AL DUEÑO
        // =========================

        NetworkObject otherNetworkObject = other.GetComponentInParent<NetworkObject>();

        if (otherNetworkObject != null && otherNetworkObject.InputAuthority == OwnerPlayer) return;
        

        HasHit = true;

        // =========================
        // IMPACTO
        // =========================

        if (RuntimeSplashRadius > 0f) DoSplash();
        else HitSingle(other);
        Runner.Despawn(Object);
    }

    void HitSingle(Collider other)
    {
        OnlineHealth health = other.GetComponentInParent<OnlineHealth>();

        if (health == null) return;

        // =========================
        // DAÑO
        // =========================
        health.TakeDamage(RuntimeDamage);
        // =========================
        // EMPUJE
        // =========================

        Rigidbody targetRb = health.GetComponent<Rigidbody>();

        if (targetRb == null) return;

        Vector3 pushDirection = rb.linearVelocity.sqrMagnitude > 0.01f ? rb.linearVelocity.normalized : MoveDirection;

        pushDirection.y = Mathf.Max(pushDirection.y, 0.2f);

        targetRb.AddForce(pushDirection.normalized *RuntimePushForce,ForceMode.Impulse);
    }

    void DoSplash()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position,RuntimeSplashRadius,~0,QueryTriggerInteraction.Ignore);

        HashSet<OnlineHealth> damagedTargets = new HashSet<OnlineHealth>();

        foreach (Collider col in hits)
        {
            OnlineHealth health = col.GetComponentInParent<OnlineHealth>();

            if (health == null) continue;

            // Evitar múltiples impactos
            // sobre el mismo jugador.
            if (!damagedTargets.Add(health)) continue;

            NetworkObject targetNetworkObject = health.GetComponent<NetworkObject>();

            // No dañar al propietario.
            if (targetNetworkObject != null && targetNetworkObject.InputAuthority == OwnerPlayer) continue;
            

            // =========================
            // FALLOFF
            // =========================

            float distance = Vector3.Distance(transform.position,health.transform.position);

            float falloff = 1f - Mathf.Clamp01(distance /RuntimeSplashRadius);

            float finalDamage = Mathf.Max(RuntimeDamage * falloff, RuntimeDamage * 0.2f);

            // =========================
            // DAÑO
            // =========================

            health.TakeDamage(finalDamage);

            // =========================
            // EMPUJE
            // =========================

            Rigidbody targetRb = health.GetComponent<Rigidbody>();

            if (targetRb == null) continue;

            Vector3 direction = health.transform.position - transform.position;

            if (direction.sqrMagnitude < 0.01f) direction = Vector3.up;

            direction.Normalize();

            direction.y = Mathf.Max(direction.y,0.3f);

            float finalPush = RuntimePushForce * Mathf.Max(falloff, 0.2f);
            targetRb.AddForce(direction.normalized * finalPush,ForceMode.Impulse);
        }
    }
}