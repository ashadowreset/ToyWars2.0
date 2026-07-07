using UnityEngine;

public class GunWeapon : RangedWeaponBase
{
    [Header("Pistola")]
    public float projectileSpeed  = 25f;
    public float pushForce        = 12f;
    public float projectileDamage = 999f;

    public GameObject bulletPrefab;

    public Transform muzzle;

    void Awake()
    {
        weaponName = "Pistola";
        cooldown   = 0.25f;
    }

    void Start()
    {
        if (bulletPrefab == null)
            bulletPrefab = Resources.Load<GameObject>("Prefabs/WaterBullet");

        if (bulletPrefab == null)
            Debug.LogError("[GUN] No se encontró el prefab WaterBullet en Resources/Prefabs/");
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

        GameObject bulletGo = Object.Instantiate(bulletPrefab, spawnPos, Quaternion.LookRotation(fireDir));
        bulletGo.name = "WaterBullet";

        var bulletCol = bulletGo.GetComponent<Collider>();
        if (bulletCol != null)
        {
            foreach (var c in user.GetComponentsInChildren<Collider>())
                Physics.IgnoreCollision(bulletCol, c);
        }

        var proj = bulletGo.GetComponent<Projectile>();
        if (proj == null) proj = bulletGo.AddComponent<Projectile>();
        proj.speed     = projectileSpeed;
        proj.pushForce = pushForce    * user.KnockbackMultiplier;
        proj.damage    = projectileDamage * user.DamageMultiplier;
        proj.owner     = user.gameObject;
        proj.Launch(fireDir);
    }
}
