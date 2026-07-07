using UnityEngine;

public class AIController : MonoBehaviour
{
    [Header("Dificultad")]
    [Range(0.1f, 2f)] public float moveSpeedMultiplier = 1f;
    [Range(0f, 3f)] public float damageMult = 1f;
    [Range(0f, 3f)] public float knockbackMult = 1f;

    [Header("Humanización (Comportamiento realista)")]
    [Range(0.05f, 0.5f)] public float reactionTime = 0.25f;
    [Range(0f, 20f)] public float aimInaccuracy = 10f;
    [Range(0f, 1f)] public float attackHesitation = 0.35f;

    [Header("Distancias")]
    public float pickupRadius = 3.0f;
    public float attackRange = 2.5f;
    public float tooCloseRange = 1.0f;
    public float gunRange = 6f;
    public float hazardRadius = 2f;

    [Header("Borde")]
    public float edgeLookAhead = 1.2f;

    [Header("Movimiento")]
    public float strafeSwitchMin = 0.8f;
    public float strafeSwitchMax = 2.0f;

    private PlayerController pc;
    private Rigidbody rb;
    private Transform enemy;

    private float initDelay = 0.5f;
    private bool initDone = false;

    private float strafeSide = 1f;
    private float strafeSwitchTimer;
    private float jumpCooldown;
    private float jumpCheckTimer;
    private bool jumpQueued;

    private bool edgeRetreating;
    private Vector3 edgeRetreatDir;
    private float edgeRetreatTimer;
    private int edgeBrakeStrikes;
    private float edgeBrakeStrikeTimer;

    private Vector3 netCheckOrigin;
    private float netCheckTimer;
    private Vector3 unstuckDir;
    private float unstuckTimer;

    private float decisionTimer;
    private Vector3 cachedMove;
    private bool cachedAction;
    private Vector3 cachedLook;

    private static readonly float[] SafeAngles = { 0f, 90f, -90f, 45f, -45f, 135f, -135f, 180f };

    void Awake()
    {
        pc = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        strafeSwitchTimer = Random.Range(strafeSwitchMin, strafeSwitchMax);
        jumpCheckTimer = Random.Range(2f, 5f);
        FindEnemy();
        ApplyDifficulty();
    }

    void ApplyDifficulty()
    {
        pc.DamageMultiplier = damageMult;
        pc.KnockbackMultiplier = knockbackMult;
    }

    void FindEnemy()
    {
        var all = FindObjectsByType<PlayerController>(
            FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        foreach (var p in all)
            if (p != pc) { enemy = p.transform; return; }
    }

    void Update()
    {
        if (pc == null) return;

        if (pc.InputLocked)
        {
            pc.SetAIInput(Vector3.zero, false, false);
            return;
        }

        initDelay -= Time.deltaTime;
        if (initDelay > 0f)
        {
            pc.SetAIInput(Vector3.zero, false, false);
            return;
        }

        if (!initDone)
        {
            initDone = true;
            netCheckOrigin = transform.position;
            netCheckTimer = 0f;
        }

        if (enemy == null) FindEnemy();

        TickTimers();
        TickNetStuck();

        bool jump = ConsumeJump();

        if (unstuckTimer > 0f)
        {
            pc.SetAIInput(SafeEscape() * moveSpeedMultiplier, jump, false);
            return;
        }

        if (HandleEdgeBrake())
        {
            pc.SetAIInput(edgeRetreatDir * moveSpeedMultiplier, false, false);
            return;
        }

        if (TryFleeHazard(out Vector3 fleeDir))
        {
            pc.SetAIInput(fleeDir * moveSpeedMultiplier, jump, false);
            return;
        }

        decisionTimer -= Time.deltaTime;
        if (decisionTimer <= 0f)
        {
            decisionTimer = reactionTime + Random.Range(-0.05f, 0.05f);

            if (!pc.HasWeapon)
                CalculateSearchWeapon();
            else
                CalculateCombat();
        }

        pc.SetAIInput(cachedMove * moveSpeedMultiplier, jump, cachedAction, cachedLook);
    }

    bool HandleEdgeBrake()
    {
        edgeBrakeStrikeTimer -= Time.deltaTime;
        if (edgeBrakeStrikeTimer <= 0f) edgeBrakeStrikes = 0;

        edgeRetreatTimer -= Time.deltaTime;
        if (edgeRetreating && edgeRetreatTimer > 0f) return true;
        edgeRetreating = false;

        if (rb == null) return false;
        Vector3 hVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (hVel.sqrMagnitude < 4f) return false;

        Vector3 velDir = hVel.normalized;
        Vector3 origin = transform.position + velDir * edgeLookAhead + Vector3.up * 0.4f;
        int mask = ~LayerMask.GetMask("Player");

        if (!Physics.Raycast(origin, Vector3.down, 3f, mask))
        {
            rb.AddForce(-hVel, ForceMode.VelocityChange);
            edgeRetreating = true;
            edgeRetreatDir = -velDir;
            edgeRetreatTimer = 0.5f;

            edgeBrakeStrikes++;
            edgeBrakeStrikeTimer = 2f;

            if (edgeBrakeStrikes >= 2)
            {
                edgeBrakeStrikes = 0;
                edgeBrakeStrikeTimer = 0f;
                edgeRetreating = false;
                Vector3 perp = new Vector3(-velDir.z, 0f, velDir.x);
                unstuckDir = perp;
                unstuckTimer = Random.Range(1.0f, 1.8f);
                netCheckOrigin = transform.position;
                netCheckTimer = 0f;
                return false;
            }

            return true;
        }
        return false;
    }

    void TickTimers()
    {
        strafeSwitchTimer -= Time.deltaTime;
        jumpCooldown -= Time.deltaTime;
        jumpCheckTimer -= Time.deltaTime;

        if (strafeSwitchTimer <= 0f)
        {
            strafeSide = Random.value > 0.5f ? 1f : -1f;
            strafeSwitchTimer = Random.Range(strafeSwitchMin, strafeSwitchMax);
        }

        if (jumpCheckTimer <= 0f)
        {
            jumpCheckTimer = Random.Range(3f, 7f);
            if (Random.value < 0.15f && jumpCooldown <= 0f)
            {
                jumpQueued = true;
                jumpCooldown = 3f;
            }
        }
    }

    void TickNetStuck()
    {
        unstuckTimer -= Time.deltaTime;
        netCheckTimer += Time.deltaTime;

        if (netCheckTimer >= 1.5f)
        {
            float net = Vector3.Distance(
                new Vector3(transform.position.x, 0f, transform.position.z),
                new Vector3(netCheckOrigin.x, 0f, netCheckOrigin.z));

            if (net < 0.3f && unstuckTimer <= 0f)
            {
                unstuckDir = RandomFlatDir();
                unstuckTimer = Random.Range(0.8f, 1.5f);
            }

            netCheckOrigin = transform.position;
            netCheckTimer = 0f;
        }
    }

    Vector3 RandomFlatDir()
    {
        float a = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        return new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)).normalized;
    }

    Vector3 SafeEscape()
    {
        Vector3 flat = new Vector3(unstuckDir.x, 0f, unstuckDir.z).normalized;
        int mask = ~LayerMask.GetMask("Player");

        foreach (float angle in SafeAngles)
        {
            Vector3 candidate = Quaternion.Euler(0f, angle, 0f) * flat;
            Vector3 origin = transform.position + candidate * 1.5f + Vector3.up * 0.5f;
            if (Physics.Raycast(origin, Vector3.down, 3f, mask))
                return candidate;
        }
        return Vector3.zero;
    }

    bool ConsumeJump()
    {
        if (!jumpQueued) return false;
        jumpQueued = false;
        return true;
    }

    void CalculateSearchWeapon()
    {
        GameObject weapon = FindNearestFreeWeapon();
        if (weapon == null)
        {
            cachedMove = Vector3.zero;
            cachedAction = false;
            cachedLook = Vector3.zero;
            return;
        }

        Vector3 toWeapon = weapon.transform.position - transform.position;
        toWeapon.y = 0f;
        float dist = toWeapon.magnitude;

        cachedMove = dist > 0.3f ? toWeapon.normalized : Vector3.zero;
        cachedAction = false;
        cachedLook = Vector3.zero;

        if (dist <= pickupRadius)
            pc.TryPickUp();
    }

    void CalculateCombat()
    {
        if (enemy == null)
        {
            cachedMove = Vector3.zero;
            cachedAction = false;
            cachedLook = Vector3.zero;
            return;
        }

        Vector3 toEnemy = enemy.position - transform.position;
        toEnemy.y = 0f;
        float dist = toEnemy.magnitude;

        WeaponBase wb = pc.GetCurrentWeapon();
        bool isGun = wb is RangedWeaponBase;

        cachedAction = false;

        if (isGun)
        {
            Vector3 dir = dist > 0.01f ? toEnemy.normalized : transform.forward;

            if (aimInaccuracy > 0f)
            {
                float errorAngle = Random.Range(-aimInaccuracy, aimInaccuracy);
                dir = Quaternion.Euler(0, errorAngle, 0) * dir;
            }

            Vector3 strafe = Vector3.Cross(dir, Vector3.up) * strafeSide;

            if (dist > gunRange + 2f)
                cachedMove = (dir * 0.7f + strafe * 0.3f).normalized;
            else if (dist < gunRange - 1f)
                cachedMove = (-dir * 0.5f + strafe * 0.5f).normalized;
            else
                cachedMove = strafe;

            if (Random.value > attackHesitation) cachedAction = true;
            cachedLook = dir;
        }
        else
        {
            Vector3 dir = dist > 0.01f ? toEnemy.normalized : transform.forward;

            if (dist > attackRange + 0.3f)
            {
                cachedMove = dir;
            }
            else if (dist < tooCloseRange)
            {
                cachedMove = -dir;
            }
            else
            {
                cachedMove = dir;
                if (Random.value > attackHesitation) cachedAction = true;
            }

            cachedLook = Vector3.zero;
        }
    }

    bool TryFleeHazard(out Vector3 escapeDir)
    {
        escapeDir = Vector3.zero;
        if (pc.IsGrounded) return false;

        Collider[] hits = Physics.OverlapSphere(transform.position, hazardRadius);
        foreach (var h in hits)
        {
            if (!h.isTrigger) continue;
            if (h.GetComponent<LavaDamage>() == null) continue;

            Vector3 away = transform.position - h.bounds.center;
            away.y = 0f;
            escapeDir = away.sqrMagnitude > 0.01f ? away.normalized : -transform.forward;
            return true;
        }
        return false;
    }

    GameObject FindNearestFreeWeapon()
    {
        GameObject[] weapons = GameObject.FindGameObjectsWithTag("Weapon");
        GameObject nearest = null;
        float best = float.MaxValue;

        foreach (var w in weapons)
        {
            if (w == null || !w.activeInHierarchy) continue;
            if (w.transform.parent != null &&
                w.transform.parent.GetComponentInParent<PlayerController>() != null) continue;

            float d = Vector3.Distance(transform.position, w.transform.position);
            if (d < best) { best = d; nearest = w; }
        }

        return nearest;
    }
}
