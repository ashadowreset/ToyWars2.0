using UnityEngine;
using System.Collections;

public class ChaosEventManager : MonoBehaviour
{
    [Header("Prefab Sky")]
    public GameObject blockPrefab;

    [Header("Área de spawn (cubre toda la escena)")]
    public float areaMinX    = -20f;
    public float areaMaxX    =  35f;
    public float areaMinZ    = -25f;
    public float areaMaxZ    =   5f;
    public float spawnHeight =  25f;

    [Header("Skys")]
    public float initialDelay    = 5f;
    public float intervalSeconds = 20f;
    public int   skysBeforeLava  = 2;

    [Header("Lava Zone")]
    public GameObject lavaZone;

    [Header("Plataformas")]
    public DisappearingPlatformManager platformManager;

    [Header("Audio")]
    public AudioClip    waveStartClip;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake  = false;
        audioSource.spatialBlend = 0f;

        if (waveStartClip == null)
            waveStartClip = Resources.Load<AudioClip>("Audio/ComienzoDeOleada");

        if (lavaZone != null) lavaZone.SetActive(false);

        if (platformManager == null)
            platformManager = GetComponent<DisappearingPlatformManager>();

        StartCoroutine(GameSequence());
    }

    IEnumerator GameSequence()
    {
        yield return new WaitForSeconds(initialDelay);

        PlayHorn();
        for (int i = 0; i < skysBeforeLava; i++)
        {
            SpawnBlock();
            yield return new WaitForSeconds(intervalSeconds);
        }

        PlayHorn();
        yield return new WaitForSeconds(2f);

        if (lavaZone != null) lavaZone.SetActive(true);
        if (platformManager != null) platformManager.StartSequence();
    }

    void SpawnBlock()
    {
        if (blockPrefab == null) return;
        float x  = Random.Range(areaMinX, areaMaxX);
        float z  = Random.Range(areaMinZ, areaMaxZ);
        var   go = Instantiate(blockPrefab, new Vector3(x, spawnHeight, z), Quaternion.identity);
        go.AddComponent<SkyDropIndicator>();
    }

    void PlayHorn()
    {
        if (waveStartClip != null && audioSource != null)
            audioSource.PlayOneShot(waveStartClip);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.3f, 0f, 0.4f);
        Vector3 center = new Vector3((areaMinX + areaMaxX) * 0.5f, spawnHeight, (areaMinZ + areaMaxZ) * 0.5f);
        Vector3 size   = new Vector3(areaMaxX - areaMinX, 0.5f, areaMaxZ - areaMinZ);
        Gizmos.DrawCube(center, size);
        Gizmos.DrawWireCube(center, size);
    }
}
