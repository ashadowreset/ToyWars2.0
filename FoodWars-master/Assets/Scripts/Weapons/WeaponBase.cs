using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public abstract class WeaponBase : MonoBehaviour
{
    [Header("Arma")]
    public string weaponName = "Arma";
    public float  cooldown   = 0.5f;

    public abstract void Use(PlayerController user);

    private float _pickupCooldownUntil = 0f;

    public void StartPickupCooldown(float seconds = 0.8f)
    {
        _pickupCooldownUntil = Time.time + seconds;
    }

    public bool CanBePickedUp()
    {
        return transform.parent == null && Time.time >= _pickupCooldownUntil;
    }

    void OnTriggerEnter(Collider other) => TryPickup(other);
    void OnTriggerStay(Collider other)  => TryPickup(other);

    void TryPickup(Collider other)
    {
        if (transform.parent != null) return;
        if (Time.time < _pickupCooldownUntil) return;

        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null) return;
        if (player.HasWeapon) return;

        player.ForceEquipWeapon(gameObject);
    }
}
