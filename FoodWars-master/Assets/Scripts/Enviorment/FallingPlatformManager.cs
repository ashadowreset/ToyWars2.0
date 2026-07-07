using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallingPlatformManager : MonoBehaviour
{
    [Header("Plataformas (en orden de caída)")]
    public GameObject[] platforms;

    [Header("Tiempos")]
    public float intervalBetweenFalls = 20f;
    public float warningDuration      = 3f;

    [Header("Visual de advertencia")]
    public float shakeIntensity = 0.05f;
    public Color warningColor   = Color.red;

    private int currentIndex = 0;

    void Start()
    {
        if (platforms == null || platforms.Length == 0) return;
        StartCoroutine(FallSequence());
    }

    IEnumerator FallSequence()
    {
        yield return new WaitForSeconds(intervalBetweenFalls);

        while (currentIndex < platforms.Length)
        {
            GameObject platform = platforms[currentIndex];
            if (platform != null)
            {
                yield return StartCoroutine(WarnAndFall(platform));
            }
            currentIndex++;

            if (currentIndex < platforms.Length)
                yield return new WaitForSeconds(intervalBetweenFalls);
        }
    }

    IEnumerator WarnAndFall(GameObject platform)
    {
        Renderer[] renderers = platform.GetComponentsInChildren<Renderer>();
        Dictionary<Renderer, Color> originalColors = new Dictionary<Renderer, Color>();
        foreach (var r in renderers)
            originalColors[r] = r.material.color;

        Vector3 originalPos = platform.transform.position;
        float elapsed = 0f;
        float flashTimer = 0f;
        bool flashOn = false;

        while (elapsed < warningDuration)
        {
            elapsed   += Time.deltaTime;
            flashTimer += Time.deltaTime;

            if (flashTimer >= 0.2f)
            {
                flashTimer = 0f;
                flashOn = !flashOn;
                foreach (var r in renderers)
                    r.material.color = flashOn ? warningColor : originalColors[r];
            }

            float shakeX = Random.Range(-shakeIntensity, shakeIntensity);
            float shakeZ = Random.Range(-shakeIntensity, shakeIntensity);
            platform.transform.position = originalPos + new Vector3(shakeX, 0, shakeZ);

            yield return null;
        }

        platform.transform.position = originalPos;
        foreach (var r in renderers)
            r.material.color = originalColors[r];

        Rigidbody rb = platform.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = platform.AddComponent<Rigidbody>();
            rb.interpolation = RigidbodyInterpolation.Interpolate;
        }
        rb.isKinematic = false;
        rb.useGravity  = true;
        rb.mass        = 999f;

        Destroy(platform, 6f);
    }
}
