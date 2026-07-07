using UnityEngine;

public class SkyDropIndicator : MonoBehaviour
{
    private GameObject shadow;

    void Start()
    {
        shadow      = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        shadow.name = "DropShadow";

        Destroy(shadow.GetComponent<Collider>());

        var rend   = shadow.GetComponent<Renderer>();
        var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        if (shader != null)
            rend.material = new Material(shader) { color = new Color(1f, 0.45f, 0f) };
    }

    void Update()
    {
        if (shadow == null) return;

        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, 200f))
        {
            float dist  = hit.distance;
            float scale = Mathf.Lerp(1.2f, 3.5f, dist / 25f);

            shadow.transform.position   = hit.point + Vector3.up * 0.05f;
            shadow.transform.localScale = new Vector3(scale, 0.02f, scale);
        }
    }

    void OnDestroy()
    {
        if (shadow != null) Destroy(shadow);
    }
}
