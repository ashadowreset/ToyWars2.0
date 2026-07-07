using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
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

    [Header("Input Config - Teclado")]
    public bool isPlayer1;
    public string horizontalAxis;
    public string verticalAxis;
    public KeyCode jumpKey;
    public KeyCode attackKey;

    [Header("Input Config - Gamepad (opcional)")]
    public string joyHorizontalAxis = "";
    public string joyVerticalAxis = "";
    public KeyCode joyJumpKey = KeyCode.None;
    public KeyCode joyAttackKey = KeyCode.None;
    public KeyCode joyDropKey = KeyCode.None;

    [Header("Interaction & Combat")]
    public Transform hand;
    private GameObject currentWeaponObject;
    private float nextAttackTime;

    public bool InputLocked { get; set; }
    public bool ShootingLocked { get; set; }
    public bool HasWeapon => currentWeaponObject != null;
    public bool IsAIControlled { get; set; }
    public float DamageMultiplier { get; set; } = 1f;
    public float KnockbackMultiplier { get; set; } = 1f;

    private Vector3 aiMoveDir;
    private bool aiJumpThisFrame;
    private bool aiActionThisFrame;
    private Vector3 aiLookDir;

    public void SetAIInput(Vector3 move, bool jump, bool action, Vector3 lookDir = default)
    {
        aiMoveDir = move;
        aiJumpThisFrame = jump;
        aiActionThisFrame = action;
        aiLookDir = lookDir;
    }

    public WeaponBase GetCurrentWeapon()
    {
        if (currentWeaponObject == null) return null;
        return currentWeaponObject.GetComponent<WeaponBase>();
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

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();

        rb.linearDamping = 4f;
        rb.angularDamping = 5f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.constraints = RigidbodyConstraints.FreezeRotationX
                       | RigidbodyConstraints.FreezeRotationY
                       | RigidbodyConstraints.FreezeRotationZ;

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
        wasGrounded = isGrounded;
        CheckGround();
        if (InputLocked) { moveDir = Vector3.zero; return; }
        ReadMovement();
        HandleJump();
        HandleAttackOrPickup();
        if (currentWeaponObject == null) TryPickUp();
        HandleDrop();
        DetectLanding();
    }

    void FixedUpdate()
    {
        if (InputLocked)
        {
            rb.linearVelocity = isGrounded
                ? Vector3.zero
                : new Vector3(0f, rb.linearVelocity.y, 0f);
            return;
        }
        ApplyExtraGravity();
        ApplyMovement();
        RotateTowardMovement();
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

        isGrounded = Physics.SphereCast(
            transform.position + Vector3.up * 0.4f,
            0.32f,
            Vector3.down,
            out _,
            groundCheckDist + 0.5f,
            mask,
            QueryTriggerInteraction.Ignore);

        if (!isGrounded)
            isGrounded = Physics.Raycast(
                transform.position + Vector3.up * 0.1f,
                Vector3.down,
                0.35f,
                mask,
                QueryTriggerInteraction.Ignore);
    }

    void DetectLanding()
    {
        if (!wasGrounded && isGrounded && !squishing)
            StartCoroutine(LandingSquish());
    }

    void ReadMovement()
    {
        if (IsAIControlled)
        {
            moveDir = aiMoveDir;
            if (moveDir.sqrMagnitude > 1f) moveDir.Normalize();
            return;
        }

        float h = 0f, v = 0f;

        if (!string.IsNullOrEmpty(horizontalAxis)) h = Input.GetAxisRaw(horizontalAxis);
        if (!string.IsNullOrEmpty(verticalAxis)) v = Input.GetAxisRaw(verticalAxis);

        if (!string.IsNullOrEmpty(joyHorizontalAxis))
        {
            float jh = Input.GetAxisRaw(joyHorizontalAxis);
            if (Mathf.Abs(jh) > Mathf.Abs(h)) h = jh;
        }
        if (!string.IsNullOrEmpty(joyVerticalAxis))
        {
            float jv = Input.GetAxisRaw(joyVerticalAxis);
            if (Mathf.Abs(jv) > Mathf.Abs(v)) v = jv;
        }

        moveDir = new Vector3(h, 0, v);

        if (moveDir.sqrMagnitude > 0.01f)
            moveDir.Normalize();
    }

    void HandleJump()
    {
        bool jumpPressed = IsAIControlled
            ? aiJumpThisFrame
            : Input.GetKeyDown(jumpKey)
              || (joyJumpKey != KeyCode.None && Input.GetKeyDown(joyJumpKey));
        if (IsAIControlled) aiJumpThisFrame = false;
        if (jumpPressed && isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void HandleAttackOrPickup()
    {
        bool actionPressed = IsAIControlled
            ? aiActionThisFrame
            : Input.GetKeyDown(attackKey)
              || (joyAttackKey != KeyCode.None && Input.GetKeyDown(joyAttackKey));
        if (IsAIControlled) aiActionThisFrame = false;
        if (!actionPressed) return;
        if (currentWeaponObject == null) TryPickUp();
        else if (!ShootingLocked && Time.time >= nextAttackTime) Attack();
    }

    void HandleDrop()
    {
        bool dropPressed = Input.GetKeyDown(KeyCode.G)
            || (joyDropKey != KeyCode.None && Input.GetKeyDown(joyDropKey));

        if (dropPressed && currentWeaponObject != null)
        {
            if (!SceneManager.GetActiveScene().name.Contains("Level4"))
            {
                DropWeapon();
            }
        }
    }

    void ApplyExtraGravity()
    {
        float multiplier = rb.linearVelocity.y < 0f ? fallGravityMultiplier : extraGravityMultiplier;
        if (multiplier > 1f)
            rb.AddForce(Physics.gravity * (multiplier - 1f), ForceMode.Acceleration);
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
                visualBody.localPosition = Vector3.Lerp(
                    visualBody.localPosition, pos, Time.deltaTime * 20f);
            }
            else
            {
                float squash = t * 0.07f * ratio;
                Vector3 targetScale = new Vector3(
                    visualBodyBaseLocalScale.x * (1f + squash * 0.5f),
                    visualBodyBaseLocalScale.y * (1f - squash),
                    visualBodyBaseLocalScale.z * (1f + squash * 0.5f));
                visualBody.localScale = Vector3.Lerp(
                    visualBody.localScale, targetScale, Time.deltaTime * 22f);
            }
        }
        else
        {
            bobTimer = 0f;
            if (visualBody != transform)
            {
                visualBody.localPosition = Vector3.Lerp(
                    visualBody.localPosition, visualBodyBaseLocalPos, Time.deltaTime * 12f);
            }
            visualBody.localScale = Vector3.Lerp(
                visualBody.localScale, visualBodyBaseLocalScale, Time.deltaTime * 12f);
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
            visualBody.localScale = new Vector3(
                visualBodyBaseLocalScale.x * (1f + squishAmount * 0.4f * p),
                visualBodyBaseLocalScale.y * (1f - squishAmount * p),
                visualBodyBaseLocalScale.z * (1f + squishAmount * 0.4f * p));
            yield return null;
        }

        t = 0f;
        while (t < half)
        {
            t += Time.deltaTime;
            float p = t / half;
            visualBody.localScale = Vector3.Lerp(
                new Vector3(
                    visualBodyBaseLocalScale.x * (1f + squishAmount * 0.4f),
                    visualBodyBaseLocalScale.y * (1f - squishAmount),
                    visualBodyBaseLocalScale.z * (1f + squishAmount * 0.4f)),
                visualBodyBaseLocalScale,
                p);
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
        Vector3 center = transform.position + Vector3.up * 0.9f;
        Collider[] nearby = Physics.OverlapSphere(center, 2f, ~0, QueryTriggerInteraction.Collide);

        WeaponBase best = null;
        float bestDist = float.MaxValue;

        foreach (var col in nearby)
        {
            WeaponBase wb = col.GetComponentInParent<WeaponBase>();
            if (wb == null) continue;
            if (wb.gameObject == gameObject) continue;
            if (!wb.CanBePickedUp()) continue;

            float d = Vector3.SqrMagnitude(wb.transform.position - center);
            if (d < bestDist)
            {
                bestDist = d;
                best = wb;
            }
        }

        if (best != null)
            EquipWeapon(best.gameObject);
    }

    void EquipWeapon(GameObject weaponObj)
    {
        currentWeaponObject = weaponObj;
        if (weaponObj.TryGetComponent<Rigidbody>(out var wRb)) wRb.isKinematic = true;
        foreach (var col in weaponObj.GetComponentsInChildren<Collider>())
            col.enabled = false;
        weaponObj.transform.parent = hand;

        var meleeWp = weaponObj.GetComponent<MeleeWeapon>();
        var rangedWp = weaponObj.GetComponent<RangedWeapon>();

        if (meleeWp != null)
        {
            weaponObj.transform.localPosition = meleeWp.handLocalPosition;
            weaponObj.transform.localRotation = Quaternion.Euler(meleeWp.handLocalRotation);
            weaponObj.transform.localScale = meleeWp.handLocalScale;
        }
        else if (rangedWp != null)
        {
            weaponObj.transform.localPosition = rangedWp.handLocalPosition;
            weaponObj.transform.localRotation = Quaternion.Euler(rangedWp.handLocalRotation);
            weaponObj.transform.localScale = rangedWp.handLocalScale;
        }
        else if (weaponObj.GetComponent<SwordWeapon>() != null)
        {
            weaponObj.transform.localPosition = new Vector3(0.1f, 0.5f, 0.3f);
            weaponObj.transform.localRotation = Quaternion.Euler(0, 0, -15f);
            weaponObj.transform.localScale = Vector3.one;
        }
        else if (weaponObj.GetComponent<GunWeapon>() != null)
        {
            weaponObj.transform.localPosition = new Vector3(0.1f, 0f, 0.5f);
            weaponObj.transform.localRotation = Quaternion.identity;
            weaponObj.transform.localScale = Vector3.one;
        }
        else
        {
            weaponObj.transform.localPosition = new Vector3(0.3f, 0.5f, 0.4f);
            weaponObj.transform.localRotation = Quaternion.identity;
            weaponObj.transform.localScale = Vector3.one * 0.4f;
        }
    }

    void DropWeapon()
    {
        if (currentWeaponObject == null) return;

        var wb = currentWeaponObject.GetComponent<WeaponBase>();
        currentWeaponObject.transform.parent = null;

        if (currentWeaponObject.TryGetComponent<Rigidbody>(out var wRb))
        {
            wRb.isKinematic = false;
            wRb.AddForce(transform.forward * 5f, ForceMode.Impulse);
        }
        foreach (var col in currentWeaponObject.GetComponentsInChildren<Collider>())
            col.enabled = true;

        if (wb != null) wb.StartPickupCooldown(0.8f);
        currentWeaponObject = null;
    }

    void Attack()
    {
        if (currentWeaponObject == null) return;

        float cd = 0.5f;
        WeaponBase wb = currentWeaponObject.GetComponent<WeaponBase>();
        if (wb != null) cd = wb.cooldown;
        nextAttackTime = Time.time + cd;

        if (wb != null)
        {
            if (hand != null)
            {
                if (wb is SwordWeapon || wb is MeleeWeapon)
                {
                    hand.localEulerAngles = new Vector3(50, 0, 0);
                    Invoke(nameof(ResetHandRotation), 0.18f);
                }
                else if (wb is RangedWeaponBase)
                {
                    hand.localEulerAngles = new Vector3(-15, 0, 0);
                    Invoke(nameof(ResetHandRotation), 0.12f);
                }
            }
            wb.Use(this);
        }
        else
        {
            rb.AddForce(transform.forward * 4f * KnockbackMultiplier, ForceMode.Impulse);
            Collider[] hitEnemies = Physics.OverlapSphere(
                transform.position + transform.forward * 1.2f, 1.8f);
            foreach (var col in hitEnemies)
            {
                if (col.gameObject == gameObject) continue;
                Health h = col.GetComponentInParent<Health>();
                if (h == null || h.gameObject == gameObject) continue;
                h.TakeDamage(10f * DamageMultiplier, transform.position);
            }
        }
    }

    void ResetHandRotation() => hand.localEulerAngles = Vector3.zero;

    void OnDrawGizmosSelected()
    {
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(transform.position + Vector3.down * groundCheckDist, 0.28f);
    }
}
