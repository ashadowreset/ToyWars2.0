using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlipperyZone : MonoBehaviour
{
    [Header("Timing")]
    public float dryDuration  = 6f;
    public float wetDuration  = 4f;
    public float initialDelay = 3f;

    [Header("Patinaje")]
    public float wetDamping          = 0.02f;
    public float wetMoveForcePercent = 0.12f;
    public float entryBoost          = 5f;

    [Header("Visual")]
    public Color dryColor = new Color(0.38f, 0.65f, 0.28f);
    public Color wetColor = new Color(0.25f, 0.55f, 0.85f);

    private bool isWet = false;
    private Renderer[] renderers;

    private struct PlayerState
    {
        public Rigidbody        rb;
        public PlayerController pc;
        public float            origDamping;
        public float            origMoveForce;
        public bool             boosted;
    }

    private Dictionary<int, PlayerState> inside = new Dictionary<int, PlayerState>();

    void Start()
    {
        renderers = GetComponentsInChildren<Renderer>();
        SetColor(dryColor);
        StartCoroutine(CycleLoop());
        StartCoroutine(DetectLoop());
    }

    IEnumerator CycleLoop()
    {
        yield return new WaitForSeconds(initialDelay);
        while (true)
        {
            yield return new WaitForSeconds(dryDuration);
            isWet = true;
            SetColor(wetColor);
            ApplyWetToAll();
            yield return new WaitForSeconds(wetDuration);
            isWet = false;
            SetColor(dryColor);
            RestoreAll();
        }
    }

    IEnumerator DetectLoop()
    {
        while (true)
        {
            yield return new WaitForFixedUpdate();

            Vector3 center  = transform.position;
            Vector3 halfExt = transform.lossyScale * 0.5f;
            Collider[] hits = Physics.OverlapBox(center, halfExt, transform.rotation);

            var found = new HashSet<int>();
            foreach (var col in hits)
            {
                var pc = col.GetComponentInParent<PlayerController>();
                if (pc == null) continue;
                int id = pc.GetInstanceID();
                found.Add(id);

                if (!inside.ContainsKey(id))
                {
                    var rb = pc.GetComponent<Rigidbody>();
                    if (rb == null) continue;
                    var state = new PlayerState
                    {
                        rb            = rb,
                        pc            = pc,
                        origDamping   = rb.linearDamping,
                        origMoveForce = pc.moveForce,
                        boosted       = false,
                    };
                    inside[id] = state;
                    if (isWet) ApplyWet(ref state, id);
                }
                else if (isWet)
                {
                    var state = inside[id];
                    if (!state.boosted)
                        ApplyWet(ref state, id);
                }
            }

            var toRemove = new List<int>();
            foreach (var kv in inside)
                if (!found.Contains(kv.Key)) toRemove.Add(kv.Key);
            foreach (var id in toRemove)
            {
                RestorePlayer(inside[id]);
                inside.Remove(id);
            }
        }
    }

    void ApplyWet(ref PlayerState s, int id)
    {
        s.rb.linearDamping = wetDamping;
        s.pc.moveForce     = s.origMoveForce * wetMoveForcePercent;

        if (!s.boosted && entryBoost > 0f)
        {
            s.boosted = true;
            Vector3 hVel = new Vector3(s.rb.linearVelocity.x, 0f, s.rb.linearVelocity.z);
            Vector3 dir  = hVel.sqrMagnitude > 0.1f ? hVel.normalized : s.pc.transform.forward;
            s.rb.AddForce(dir * entryBoost, ForceMode.VelocityChange);
        }

        inside[id] = s;
    }

    void ApplyWetToAll()
    {
        var keys = new List<int>(inside.Keys);
        foreach (var id in keys)
        {
            var s = inside[id];
            ApplyWet(ref s, id);
        }
    }

    void RestoreAll()
    {
        var keys = new List<int>(inside.Keys);
        foreach (var id in keys)
        {
            var s = inside[id];
            s.boosted = false;
            inside[id] = s;
            RestorePlayer(s);
        }
    }

    void RestorePlayer(PlayerState s)
    {
        if (s.rb != null) s.rb.linearDamping = s.origDamping;
        if (s.pc != null) s.pc.moveForce     = s.origMoveForce;
    }

    void SetColor(Color col)
    {
        foreach (var r in renderers)
        {
            if (r.material.HasProperty("_BaseColor"))
                r.material.SetColor("_BaseColor", col);
            else
                r.material.color = col;
        }
    }
}
