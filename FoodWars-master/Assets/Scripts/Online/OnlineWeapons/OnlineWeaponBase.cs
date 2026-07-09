using Fusion;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public abstract class OnlineWeaponBase : NetworkBehaviour
{
    [Header("Arma")]
    public string weaponName = "Arma";
    public float cooldown = 0.5f;

    [Networked]
    public NetworkBool IsEquipped { get; set; }

    [Networked]
    public PlayerRef OwnerPlayer { get; set; }

    [Networked]
    private TickTimer PickupCooldown { get; set; }

    public abstract void Use(OnlinePlayerController user);

    public bool CanBePickedUp()
    {
        if (IsEquipped) return false;
        return PickupCooldown.ExpiredOrNotRunning(Runner);
    }

    public void StartPickupCooldown(float seconds = 0.8f)
    {
        if (!Object.HasStateAuthority) return;
        PickupCooldown = TickTimer.CreateFromSeconds(Runner,seconds);
    }

    public void SetEquipped(PlayerRef player)
    {
        if (!Object.HasStateAuthority) return;
        IsEquipped = true;
        OwnerPlayer = player;
        PickupCooldown = TickTimer.None;
    }

    public void SetDropped(float cooldownSeconds = 0.8f)
    {
        if (!Object.HasStateAuthority) return;
        IsEquipped = false;
        OwnerPlayer = PlayerRef.None;
        PickupCooldown = TickTimer.CreateFromSeconds(Runner,cooldownSeconds);
    }

    public override void Spawned()
    {
        if (!Object.HasStateAuthority) return;
        IsEquipped = false;
        OwnerPlayer = PlayerRef.None;
        PickupCooldown = TickTimer.None;
    }
}