using System.Collections;
using UnityEngine;

public class RollingObjectSpawner : MonoBehaviour
{
    [Header("Configuración")]
    public float spawnInterval  = 3.5f;
    public float initialDelay   = 4f;
    public int   objectsPerWave = 2;
    public float spawnHeight    = 12f;

    [Header("Área de spawn (mitades)")]
    public float areaHalfX = 18f;
    public float areaHalfZ = 12f;

    enum ShapeType { Sphere, Cylinder }

    static readonly Color[] colors =
    {
        new Color(1f, 0.3f, 0.1f),
        new Color(0.2f, 0.5f, 0.9f),
        new Color(1f, 0.85f, 0.1f),
        new Color(0.3f, 0.8f, 0.3f),
        new Color(0.9f, 0.4f, 0.9f),
    };

    void Start() => StartCoroutine(SpawnLoop());

    IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(initialDelay);

        while (true)
        {
            for (int i = 0; i < objectsPerWave; i++)
                SpawnOne();

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnOne()
    {
        Vector3 spawnPos = new Vector3(
            transform.position.x + Random.Range(-areaHalfX, areaHalfX),
            transform.position.y + spawnHeight,
            transform.position.z + Random.Range(-areaHalfZ, areaHalfZ)
        );

        ShapeType shape = (Random.value > 0.5f) ? ShapeType.Sphere : ShapeType.Cylinder;
        float size = Random.Range(1.5f, 2.8f);

        GameObject go;
        if (shape == ShapeType.Sphere)
            go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        else
            go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);

        go.name = "RollingObject";
        go.transform.position   = spawnPos;
        go.transform.localScale = Vector3.one * size;

        ApplyColor(go, colors[Random.Range(0, colors.Length)]);

        go.transform.rotation = Random.rotation;

        var rb              = go.AddComponent<Rigidbody>();
        rb.mass             = size * 1.5f;
        rb.angularDamping   = 0.05f;
        rb.linearDamping    = 0.1f;

        Vector3 lateralPush = new Vector3(
            Random.Range(-4f, 4f), 0f, Random.Range(-4f, 4f));
        rb.AddForce(lateralPush, ForceMode.Impulse);

        go.AddComponent<RollingCrusher>();
    }

    static void ApplyColor(GameObject go, Color color)
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit")
                  ?? Shader.Find("Standard");
        if (shader == null) return;
        go.GetComponent<Renderer>().material = new Material(shader) { color = color };
    }
}
