using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Fusion;

public class OnlinePlayerController : NetworkBehaviour
{
    [Header("Movement - Party Animals")]
    public float moveForce = 95f;
    public float maxSpeed = 9f;
    public float jumpForce = 8.5f;
    [Range(0f, 1f)]
    public float airControlMultiplier = 0.55f;

    [Header("Feel")]
    public float leanAngle = 22f;
    public float leanSpeed = 9f;
    public float rotationSpeed = 7f;

    [Header("Bob al correr")]
    public float bobFrequency = 9f;
    public float bobAmplitude = 0.07f;

    [Header("Squish al aterrizar")]
    public float squishAmount = 0.3f;
    public float squishDuration = 0.18f;

    [Header("Gravity")]
    public float extraGravityMultiplier = 2.8f;
    public float fallGravityMultiplier = 5f;

    [Header("Ground Check")]
    public float groundCheckDist = 0.15f;
    public LayerMask groundMask;

    [Header("Interaction & Combat")]
    public Transform hand;
    private GameObject currentWeaponObject;
    [Networked]
    private NetworkObject CurrentWeaponNetworkObject { get; set; }
    private TickTimer attackCooldown;

    public bool InputLocked { get; set; }
    public bool ShootingLocked { get; set; }
    public bool HasWeapon => CurrentWeaponNetworkObject != null;
    public bool IsAIControlled { get; set; }
    public float DamageMultiplier { get; set; } = 1f;
    public float KnockbackMultiplier { get; set; } = 1f;

    private Vector3 aiMoveDir;
    private bool aiJumpThisFrame;
    private bool aiActionThisFrame;
    private Vector3 aiLookDir;
    private NetworkButtons previousButtons;

    public void SetAIInput(Vector3 move, bool jump, bool action, Vector3 lookDir = default)
    {
        aiMoveDir = move;
        aiJumpThisFrame = jump;
        aiActionThisFrame = action;
        aiLookDir = lookDir;
    }

    public OnlineWeaponBase GetCurrentWeapon()
    {
        if (CurrentWeaponNetworkObject == null) return null;
        return CurrentWeaponNetworkObject.GetComponent<OnlineWeaponBase>();
    }

    private Rigidbody rb;
    private Animator animator;
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private bool isGrounded;
    public bool IsGrounded => isGrounded;
    private bool wasGrounded;
    private Vector3 moveDir;
    private Transform visualBody;
    private Vector3 visualBodyBaseLocalPos;
    private Vector3 visualBodyBaseLocalScale;
    private float bobTimer;
    private bool squishing;

    [Networked]
    public NetworkBool GameEndedLocked { get; private set; }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();

        rb.linearDamping = 4f;
        rb.angularDamping = 5f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;

        Transform possibleVisual = transform.Find("Visual") ?? transform.Find("Body") ?? transform.Find("Model");
        visualBody = possibleVisual != null ? possibleVisual : transform;
    }

    void Start()
    {
        visualBodyBaseLocalPos = visualBody.localPosition;
        visualBodyBaseLocalScale = visualBody.localScale;
    }

    void Update()
    {
        bool previousGrounded = isGrounded;
        CheckGround();
        if (!previousGrounded && isGrounded && !squishing) StartCoroutine(LandingSquish());
    }

    public override void FixedUpdateNetwork()
    {
        if (InputLocked || GameEndedLocked)
        {
            rb.linearVelocity = isGrounded ? Vector3.zero : new Vector3(0f,rb.linearVelocity.y,0f);
            moveDir = Vector3.zero;
            return;
        }
        if (!GetInput(out NetworkInputData data)) return;
        // =========================
        // MOVIMIENTO
        // =========================

        moveDir = new Vector3(data.Move.x,0f,data.Move.y);
        if (moveDir.sqrMagnitude > 1f) moveDir.Normalize();
        // =========================
        // BOTONES PRESIONADOS
        // =========================
        NetworkButtons pressed = data.Buttons.GetPressed(previousButtons);
        // Guardamos estado actual
        previousButtons = data.Buttons;
        // =========================
        // FÍSICA
        // =========================
        CheckGround();
        ApplyExtraGravity();
        ApplyMovement();
        RotateTowardMovement();
        // =========================
        // ACCIONES
        // =========================
        if (pressed.IsSet((int)InputButtons.Jump)) HandleJump();
        if (pressed.IsSet((int)InputButtons.Attack)) HandleAttackOrPickup();
        if (pressed.IsSet((int)InputButtons.Drop)) HandleDrop();
    }

    void LateUpdate()
    {
        ApplyLean();
        ApplyBob();
        UpdateAnimator();
    }

    void UpdateAnimator()
    {
        if (animator == null) return;
        Vector3 hVel = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        float normalizedSpeed = Mathf.Clamp01(hVel.magnitude / maxSpeed);
        animator.SetFloat(SpeedHash, normalizedSpeed, 0.1f, Time.deltaTime);
    }

    void CheckGround()
    {
        int mask = groundMask != 0 ? (int)groundMask : Physics.DefaultRaycastLayers;
        isGrounded = Physics.SphereCast(transform.position + Vector3.up * 0.4f,0.32f,Vector3.down,out _,groundCheckDist + 0.5f,mask,QueryTriggerInteraction.Ignore);
        if (!isGrounded) isGrounded = Physics.Raycast(transform.position + Vector3.up * 0.1f,Vector3.down,0.35f,mask,QueryTriggerInteraction.Ignore);
    }

    void DetectLanding()
    {
        if (!wasGrounded && isGrounded && !squishing) StartCoroutine(LandingSquish());
    }


    void HandleJump()
    {
        if (!isGrounded) return;
        rb.linearVelocity = new Vector3(rb.linearVelocity.x,0,rb.linearVelocity.z);
        rb.AddForce(Vector3.up * jumpForce,ForceMode.Impulse);
    }

    void HandleAttackOrPickup()
    {
        if (currentWeaponObject == null)
        {
            TryPickUp();
            return;
        }
        if (ShootingLocked) return;
        Attack();
    }

    void HandleDrop()
    {
        if (currentWeaponObject == null) return;
        if (SceneManager.GetActiveScene().name.Contains("Level4")) return;
        if (!Object.HasInputAuthority) return;
        NetworkObject weaponObject = currentWeaponObject.GetComponent<NetworkObject>();
        if (weaponObject == null) return;
        RPC_RequestDrop(weaponObject);
    }
    [Rpc(RpcSources.InputAuthority,RpcTargets.StateAuthority)]
    private void RPC_RequestDrop(NetworkObject weaponObject)
    {
        if (weaponObject == null) return;
        if (CurrentWeaponNetworkObject != weaponObject) return;
        OnlineWeaponBase weapon = weaponObject.GetComponent<OnlineWeaponBase>();
        if (weapon == null) return;
        if (!weapon.IsEquipped) return;
        if (weapon.OwnerPlayer != Object.InputAuthority) return;
        weapon.SetDropped(0.8f);
        CurrentWeaponNetworkObject = null;
        RPC_ConfirmDrop(weaponObject);
    }
    [Rpc(RpcSources.StateAuthority,RpcTargets.All)]
    private void RPC_ConfirmDrop(NetworkObject weaponObject)
    {
        if (weaponObject == null) return;
        if (currentWeaponObject != weaponObject.gameObject) return;
        GameObject weaponObj = currentWeaponObject;
        weaponObj.transform.SetParent(null);
        if (weaponObj.TryGetComponent<Rigidbody>(out Rigidbody weaponRb))
        {
            weaponRb.isKinematic = false;
            weaponRb.AddForce(transform.forward * 5f,ForceMode.Impulse);
        }

        foreach (Collider col in weaponObj.GetComponentsInChildren<Collider>())
            col.enabled = true;
        currentWeaponObject = null;
    }

    void ApplyExtraGravity()
    {
        float multiplier = rb.linearVelocity.y < 0f ? fallGravityMultiplier : extraGravityMultiplier;
        if (multiplier > 1f) rb.AddForce(Physics.gravity * (multiplier - 1f), ForceMode.Acceleration);
    }

    void ApplyMovement()
    {
        if (moveDir.sqrMagnitude < 0.01f) return;

        float control = isGrounded ? 1f : airControlMultiplier;
        rb.AddForce(moveDir * moveForce * control, ForceMode.Force);

        Vector3 hVel = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        if (hVel.magnitude > maxSpeed)
        {
            Vector3 capped = hVel.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(capped.x, rb.linearVelocity.y, capped.z);
        }
    }

    void ApplyLean()
    {
        if (squishing) return;

        Vector3 hVel = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        float speed = hVel.magnitude;

        if (speed > 0.3f)
        {
            Vector3 localVel = transform.InverseTransformDirection(hVel);
            float leanZ = -localVel.x / maxSpeed * leanAngle;
            float leanX = localVel.z / maxSpeed * leanAngle;

            Quaternion target = (visualBody == transform)
                ? Quaternion.Euler(leanX, visualBody.localEulerAngles.y, leanZ)
                : Quaternion.Euler(leanX, 0, leanZ);

            visualBody.localRotation = Quaternion.Lerp(
                visualBody.localRotation, target, Time.deltaTime * leanSpeed);
        }
        else
        {
            Quaternion target = (visualBody == transform)
                ? Quaternion.Euler(0, visualBody.localEulerAngles.y, 0)
                : Quaternion.identity;

            visualBody.localRotation = Quaternion.Lerp(
                visualBody.localRotation, target, Time.deltaTime * leanSpeed);
        }
    }

    void ApplyBob()
    {
        if (squishing) return;

        Vector3 hVel = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        float speed = hVel.magnitude;

        if (isGrounded && speed > 0.5f)
        {
            bobTimer += Time.deltaTime * bobFrequency;
            float t = Mathf.Sin(bobTimer);
            float ratio = Mathf.Clamp01(speed / maxSpeed);

            if (visualBody != transform)
            {
                float bob = t * bobAmplitude * ratio;
                Vector3 pos = visualBodyBaseLocalPos;
                pos.y += bob;
                visualBody.localPosition = Vector3.Lerp(visualBody.localPosition, pos, Time.deltaTime * 20f);
            }
            else
            {
                float squash = t * 0.07f * ratio;
                Vector3 targetScale = new Vector3(visualBodyBaseLocalScale.x * (1f + squash * 0.5f),visualBodyBaseLocalScale.y * (1f - squash),visualBodyBaseLocalScale.z * (1f + squash * 0.5f));
                visualBody.localScale = Vector3.Lerp(visualBody.localScale, targetScale, Time.deltaTime * 22f);
            }
        }
        else
        {
            bobTimer = 0f;
            if (visualBody != transform) visualBody.localPosition = Vector3.Lerp(visualBody.localPosition, visualBodyBaseLocalPos, Time.deltaTime * 12f);
            visualBody.localScale = Vector3.Lerp(visualBody.localScale, visualBodyBaseLocalScale, Time.deltaTime * 12f);
        }
    }

    IEnumerator LandingSquish()
    {
        squishing = true;
        float half = squishDuration * 0.5f;
        float t = 0f;

        while (t < half)
        {
            t += Time.deltaTime;
            float p = t / half;
            visualBody.localScale = new Vector3(visualBodyBaseLocalScale.x * (1f + squishAmount * 0.4f * p),visualBodyBaseLocalScale.y * (1f - squishAmount * p),visualBodyBaseLocalScale.z * (1f + squishAmount * 0.4f * p));
            yield return null;
        }

        t = 0f;
        while (t < half)
        {
            t += Time.deltaTime;
            float p = t / half;
            visualBody.localScale = Vector3.Lerp(new Vector3(visualBodyBaseLocalScale.x * (1f + squishAmount * 0.4f),visualBodyBaseLocalScale.y * (1f - squishAmount),visualBodyBaseLocalScale.z * (1f + squishAmount * 0.4f)),visualBodyBaseLocalScale,p);
            yield return null;
        }

        visualBody.localScale = visualBodyBaseLocalScale;
        squishing = false;
    }

    void RotateTowardMovement()
    {
        Vector3 rotDir = (IsAIControlled && aiLookDir.sqrMagnitude > 0.01f)
            ? aiLookDir
            : moveDir;
        if (rotDir.sqrMagnitude < 0.01f) return;
        Quaternion target = Quaternion.LookRotation(rotDir, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, target,
            Time.fixedDeltaTime * rotationSpeed * 3f);
    }

    public void ForceEquipWeapon(GameObject weaponObj)
    {
        if (currentWeaponObject != null) return;
        EquipWeapon(weaponObj);
    }

    public void TryPickUp()
    {
        if (currentWeaponObject != null) return;
        if (!Object.HasInputAuthority) return;
        Vector3 center = transform.position + Vector3.up * 0.9f;
        Collider[] nearby = Physics.OverlapSphere(center,2f,~0,QueryTriggerInteraction.Collide);
        OnlineWeaponBase bestWeapon = null;
        float bestDist = float.MaxValue;
        foreach (Collider col in nearby)
        {
            OnlineWeaponBase weapon = col.GetComponentInParent<OnlineWeaponBase>();
            if (weapon == null) continue;
            if (!weapon.CanBePickedUp()) continue;
            float distance = Vector3.SqrMagnitude(weapon.transform.position - center);

            if (distance < bestDist)
            {
                bestDist = distance;
                bestWeapon = weapon;
            }
        }
        if (bestWeapon != null) RPC_RequestPickup(bestWeapon.Object);
    }
    [Rpc(RpcSources.InputAuthority,RpcTargets.StateAuthority)]
    private void RPC_RequestPickup(NetworkObject weaponObject)
    {
        if (weaponObject == null) return;
        OnlineWeaponBase weapon = weaponObject.GetComponent<OnlineWeaponBase>();
        if (weapon == null) return;
        if (!weapon.CanBePickedUp()) return;
        if (CurrentWeaponNetworkObject != null) return;
        float distance = Vector3.Distance(transform.position,weapon.transform.position);
        if (distance > 2.5f) return;
        weapon.SetEquipped(Object.InputAuthority);
        CurrentWeaponNetworkObject = weaponObject;
        RPC_ConfirmPickup(weaponObject);
    }
    [Rpc(RpcSources.StateAuthority,RpcTargets.All)]
    private void RPC_ConfirmPickup(NetworkObject weaponObject)
    {
        if (weaponObject == null) return;
        EquipWeapon(weaponObject.gameObject);
    }

    void EquipWeapon(GameObject weaponObj)
    {
        // Validar que el arma exista
        if (weaponObj == null) return;
        // Validar que el jugador tenga una mano asignada
        if (hand == null)
        {
            Debug.LogError($"El jugador {gameObject.name} no tiene un Transform Hand asignado.");
            return;
        }
        // Validar que realmente sea un arma online
        OnlineWeaponBase onlineWeapon = weaponObj.GetComponent<OnlineWeaponBase>();

        if (onlineWeapon == null)
        {
            Debug.LogWarning($"{weaponObj.name} no tiene un componente OnlineWeaponBase.");
            return;
        }

        // Guardar referencia al arma equipada
        currentWeaponObject = weaponObj;

        // Desactivar física mientras está equipada
        if (weaponObj.TryGetComponent<Rigidbody>(out Rigidbody weaponRb))
        {
            weaponRb.linearVelocity = Vector3.zero;
            weaponRb.angularVelocity = Vector3.zero;
            weaponRb.isKinematic = true;
        }
        // Desactivar colliders mientras está en la mano
        foreach (Collider col in weaponObj.GetComponentsInChildren<Collider>())
            col.enabled = false;
        // Colocar arma como hija de la mano
        weaponObj.transform.SetParent(hand);
        // Buscar tipo de arma
        OnlineMeleeWeapon meleeWeapon = weaponObj.GetComponent<OnlineMeleeWeapon>();
        OnlineRangedWeapon rangedWeapon = weaponObj.GetComponent<OnlineRangedWeapon>();

        // Configuración para armas cuerpo a cuerpo
        if (meleeWeapon != null)
        {
            weaponObj.transform.localPosition = meleeWeapon.handLocalPosition;
            weaponObj.transform.localRotation = Quaternion.Euler(meleeWeapon.handLocalRotation);
            weaponObj.transform.localScale = meleeWeapon.handLocalScale;
        }
        // Configuración para armas a distancia
        else if (rangedWeapon != null)
        {
            weaponObj.transform.localPosition = rangedWeapon.handLocalPosition;
            weaponObj.transform.localRotation = Quaternion.Euler(rangedWeapon.handLocalRotation);
            weaponObj.transform.localScale = rangedWeapon.handLocalScale;
        }
        // Configuración genérica de respaldo
        else
        {
            weaponObj.transform.localPosition = new Vector3(0.3f, 0.5f, 0.4f);
            weaponObj.transform.localRotation = Quaternion.identity;
            weaponObj.transform.localScale = Vector3.one * 0.4f;
        }
    }

    void Attack()
    {
        if (currentWeaponObject == null) return;
        OnlineWeaponBase weapon = currentWeaponObject.GetComponent<OnlineWeaponBase>();
        if (weapon == null) return;
        if (attackCooldown.IsRunning && !attackCooldown.ExpiredOrNotRunning(Runner)) return;
        attackCooldown = TickTimer.CreateFromSeconds(Runner,weapon.cooldown);
        if (hand != null && weapon is OnlineMeleeWeapon)
        {
            hand.localEulerAngles = new Vector3(50f, 0f, 0f);
            Invoke(nameof(ResetHandRotation),0.18f);
        }
        weapon.Use(this);
    }

    void ResetHandRotation() => hand.localEulerAngles = Vector3.zero;

    void OnDrawGizmosSelected()
    {
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(transform.position + Vector3.down * groundCheckDist, 0.28f);
    }
    public override void Spawned()
    {
        Debug.Log($"Spawned {Object.InputAuthority}");
    }
    public void SetGameEndedLocked(bool locked)
    {
        if (!Object.HasStateAuthority) return;
        GameEndedLocked = locked;
    }
}
