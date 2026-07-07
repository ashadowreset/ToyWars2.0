using UnityEngine;

public class RangedWeapon : RangedWeaponBase
{
    [Header("Stats")]
    public float projectileDamage  = 25f;
    public float projectileSpeed   = 22f;
    public float pushForce         = 12f;
    public float projectileLifetime = 5f;
    public float splashRadius      = 0f;
    public bool  useGravity        = false;
    public float colliderRadius    = 0.4f;

    [Header("Posición en la mano")]
    public Vector3 handLocalPosition = new Vector3(0.4f, 0f, 0.6f);
    public Vector3 handLocalRotation = Vector3.zero;
    public Vector3 handLocalScale    = Vector3.one;

    [Header("Opcional")]
    public GameObject bulletPrefab;
    public Transform  muzzle;

    void Awake()
    {
        if (string.IsNullOrEmpty(weaponName))
            weaponName = gameObject.name;
        if (cooldown <= 0f) cooldown = 0.4f;
    }

    void Start()
    {
        if (bulletPrefab == null)
            bulletPrefab = Resources.Load<GameObject>("Prefabs/WaterBullet");
    }

    public override void Use(PlayerController user)
    {
        if (bulletPrefab == null)
        {
            bulletPrefab = Resources.Load<GameObject>("Prefabs/WaterBullet");
            if (bulletPrefab == null) return;
        }

        Vector3 fireDir = user.transform.forward;
        fireDir.y = 0f;
        if (fireDir.sqrMagnitude < 0.01f) fireDir = Vector3.forward;
        fireDir.Normalize();

        Vector3 spawnPos = muzzle != null
            ? muzzle.position
            : user.transform.position + Vector3.up * 1.1f + fireDir * 1.2f;

        var bulletGo = Object.Instantiate(bulletPrefab,
                                          spawnPos,
                                          Quaternion.LookRotation(fireDir));
        bulletGo.name = "Bullet_" + weaponName;

        var bulletCol = bulletGo.GetComponent<Collider>();
        if (bulletCol != null)
            foreach (var c in user.GetComponentsInChildren<Collider>())
                Physics.IgnoreCollision(bulletCol, c);

        var proj = bulletGo.GetComponent<Projectile>();
        if (proj == null) proj = bulletGo.AddComponent<Projectile>();

        proj.speed          = projectileSpeed;
        proj.pushForce      = pushForce           * user.KnockbackMultiplier;
        proj.damage         = projectileDamage     * user.DamageMultiplier;
        proj.lifetime       = projectileLifetime;
        proj.splashRadius   = splashRadius;
        proj.useGravity     = useGravity;
        proj.colliderRadius = colliderRadius;
        proj.owner          = user.gameObject;
        proj.Launch(fireDir);
    }
}
