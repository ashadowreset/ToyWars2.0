using Fusion;
using UnityEngine;

public class PlayerNetworkData : NetworkBehaviour
{
    [Networked, OnChangedRender(nameof(OnCharacterChanged))]
    public int CharacterIndex { get; set; } = -1;

    [Networked, OnChangedRender(nameof(OnReadyChanged))]
    public NetworkBool IsReady { get; set; }

    [Networked]
    public int SelectedLevel { get; set; } = -1;

    [Networked]
    public int PlayerNumber { get; set; }

    [Networked]
    public NetworkBool SceneLoaded { get; set; }

    [Networked]
    public int Wins { get; set; }

    // =========================================================
    // SPAWN
    // =========================================================

    public override void Spawned()
    {
        if (OnlinePlayerManager.Instance == null)
        {
            Debug.LogWarning($"{gameObject.name}: no existe OnlinePlayerManager.");
            return;
        }
        PlayerRef owner = Object.InputAuthority;
        if (owner == PlayerRef.None)
        {
            Debug.LogWarning($"{gameObject.name}: PlayerNetworkData no tiene InputAuthority.");
            return;
        }
        OnlinePlayerManager.Instance.RegisterPlayerData(owner,this);
        Debug.Log($"PlayerNetworkData registrado localmente. " + $"Player: {owner.PlayerId}");
        // Refrescar UI inicial si el selector existe.
        OnlineCharacterSelector.Instance?.RefreshAllPreviews();
        OnlineCharacterSelector.Instance?.RefreshReadyStatus();
    }
    // =========================================================
    // DESPAWN
    // =========================================================
    public override void Despawned(NetworkRunner runner,bool hasState)
    {
        if (OnlinePlayerManager.Instance == null) return;
        PlayerRef owner = Object.InputAuthority;
        if (owner == PlayerRef.None) return;
        OnlinePlayerManager.Instance.UnregisterPlayerData(owner,this);
    }
    // =========================================================
    // CHARACTER CALLBACK
    // =========================================================
    private void OnCharacterChanged()
    {
        OnlineCharacterSelector.Instance ?.RefreshAllPreviews();
    }
    // =========================================================
    // READY CALLBACK
    // =========================================================
    private void OnReadyChanged()
    {
        OnlineCharacterSelector.Instance ?.RefreshReadyStatus();
    }
}