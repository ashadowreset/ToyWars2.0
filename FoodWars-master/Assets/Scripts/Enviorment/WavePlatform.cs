using System.Collections;
using UnityEngine;

public class WavePlatform : MonoBehaviour
{
    [Header("Inclinación por peso")]
    public float maxWeightTilt = 28f;
    public float tiltSpeed     = 3f;
    public float platformHalfX = 15f;
    public float platformHalfZ = 11f;

    [Header("Olas de fondo")]
    public float waveAmplitude = 5f;
    public float waveSpeed     = 0.35f;

    [Header("Ola Gigante")]
    public float giantWaveDelay     = 20f;
    public float giantWaveInterval  = 30f;
    public float giantWaveTilt      = 22f;
    public float giantWaveDuration  = 2.5f;
    public float playerLaunchForce  = 6f;
    public float playerLaunchUpward = 14f;

    [Header("Deslizamiento por inclinación")]
    public float slideForceMultiplier = 18f;

    [Header("Audio")]
    public AudioClip waveClip;

    private Rigidbody    rb;
    private AudioSource  audioSource;
    private float        currentRoll  = 0f;
    private float        currentPitch = 0f;
    private bool         bigWaveActive = false;
    private float        bigWaveRoll  = 0f;
    private float        bigWavePitch = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic   = true;
        rb.useGravity    = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake  = false;
        audioSource.spatialBlend = 0f;

        if (waveClip == null)
            waveClip = Resources.Load<AudioClip>("Audio/ComienzoDeOleada");
    }

    void Start()
    {
        StartCoroutine(GiantWaveLoop());
    }

    IEnumerator GiantWaveLoop()
    {
        yield return new WaitForSeconds(giantWaveDelay);

        while (true)
        {
            yield return StartCoroutine(TriggerGiantWave());
            yield return new WaitForSeconds(giantWaveInterval);
        }
    }

    IEnumerator TriggerGiantWave()
    {
        if (waveClip != null) audioSource.PlayOneShot(waveClip);
        yield return new WaitForSeconds(1.5f);

        bool  useRoll = Random.value > 0.5f;
        float dir     = Random.value > 0.5f ? 1f : -1f;

        bigWaveActive = true;
        bool launched = false;

        float freq      = 1.4f;
        float duration  = giantWaveDuration;
        float t         = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float progress  = t / duration;
            float amplitude = giantWaveTilt * (1f - progress);
            float angle     = dir * amplitude * Mathf.Sin(t * freq * Mathf.PI * 2f);

            if (useRoll)  { bigWaveRoll = angle; bigWavePitch = angle * 0.3f; }
            else          { bigWavePitch = angle; bigWaveRoll = angle * 0.3f; }

            if (!launched && t > duration * 0.15f)
            {
                launched = true;
                LaunchPlayers(useRoll ? dir : 0f, useRoll ? 0f : dir);
            }

            yield return null;
        }

        bigWaveActive = false;
        bigWaveRoll   = 0f;
        bigWavePitch  = 0f;
    }

    void LaunchPlayers(float dirRoll, float dirPitch)
    {
        PlayerController[] players = FindObjectsByType<PlayerController>(
            FindObjectsInactive.Exclude, FindObjectsSortMode.None);

        foreach (var p in players)
        {
            Rigidbody pRb = p.GetComponent<Rigidbody>();
            if (pRb == null) continue;

            Vector3 launchDir = transform.right * dirRoll + transform.forward * dirPitch;
            launchDir.Normalize();

            Vector3 force = launchDir * playerLaunchForce + Vector3.up * playerLaunchUpward;
            pRb.AddForce(force, ForceMode.Impulse);
        }
    }

    void FixedUpdate()
    {
        float targetRoll;
        float targetPitch;

        if (bigWaveActive)
        {
            targetRoll  = bigWaveRoll;
            targetPitch = bigWavePitch;
            currentRoll  = Mathf.Lerp(currentRoll,  targetRoll,  Time.fixedDeltaTime * 8f);
            currentPitch = Mathf.Lerp(currentPitch, targetPitch, Time.fixedDeltaTime * 8f);
        }
        else
        {
            PlayerController[] players = FindObjectsByType<PlayerController>(
                FindObjectsInactive.Exclude, FindObjectsSortMode.None);

            float offsetX = 0f, offsetZ = 0f;
            int   count   = 0;

            foreach (var p in players)
            {
                float h = p.transform.position.y - transform.position.y;
                if (h < -1f || h > 8f) continue;
                Vector3 local = transform.InverseTransformPoint(p.transform.position);
                offsetX += local.x;
                offsetZ += local.z;
                count++;
            }

            float wave  = Mathf.Sin(Time.time  * waveSpeed * Mathf.PI * 2f);
            float waveP = Mathf.Cos(Time.time  * waveSpeed * Mathf.PI * 1.3f);

            if (count > 0)
            {
                float normX = Mathf.Clamp(offsetX / count / platformHalfX, -1f, 1f);
                float normZ = Mathf.Clamp(offsetZ / count / platformHalfZ, -1f, 1f);
                targetRoll  = -normX * maxWeightTilt + wave  * waveAmplitude * 0.4f;
                targetPitch =  normZ * maxWeightTilt + waveP * waveAmplitude * 0.25f;
            }
            else
            {
                targetRoll  = wave  * waveAmplitude;
                targetPitch = waveP * waveAmplitude * 0.6f;
            }

            currentRoll  = Mathf.Lerp(currentRoll,  targetRoll,  Time.fixedDeltaTime * tiltSpeed);
            currentPitch = Mathf.Lerp(currentPitch, targetPitch, Time.fixedDeltaTime * tiltSpeed);
        }

        rb.MoveRotation(Quaternion.Euler(currentPitch, transform.eulerAngles.y, currentRoll));

        ApplySlideForce();
    }

    void ApplySlideForce()
    {
        float slideRight   = Mathf.Sin(currentRoll  * Mathf.Deg2Rad) * slideForceMultiplier;
        float slideForward = Mathf.Sin(currentPitch * Mathf.Deg2Rad) * slideForceMultiplier;

        Vector3 slideVel = transform.right   * slideRight
                         + transform.forward * slideForward;

        PlayerController[] players = FindObjectsByType<PlayerController>(
            FindObjectsInactive.Exclude, FindObjectsSortMode.None);

        foreach (var p in players)
        {
            Rigidbody pRb = p.GetComponent<Rigidbody>();
            if (pRb == null) continue;

            float h = p.transform.position.y - transform.position.y;
            bool onPlatform = h >= -1f && h <= 8f;

            if (onPlatform)
            {
                pRb.linearDamping = 0.5f;

                Vector3 vel = pRb.linearVelocity;
                vel.x += slideVel.x * Time.fixedDeltaTime;
                vel.z += slideVel.z * Time.fixedDeltaTime;
                pRb.linearVelocity = vel;
            }
            else
            {
                pRb.linearDamping = 4f;
            }
        }
    }
}
