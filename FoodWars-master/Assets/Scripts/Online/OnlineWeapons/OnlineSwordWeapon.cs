using UnityEngine;

public class OnlineSwordWeapon : OnlineMeleeWeapon
{
    protected override void Awake()
    {
        weaponName = "Espada";
        cooldown = 0.45f;

        damage = 20f;
        attackRange = 3.5f;
        knockbackForce = 9f;
        knockbackUp = 0.25f;
        userRecoilForce = 3f;

        handLocalPosition = new Vector3(0.1f, 0.5f, 0.3f);
        handLocalRotation = new Vector3(0f, 0f, -15f);
        handLocalScale = Vector3.one;
    }
}