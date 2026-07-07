using UnityEngine;

public class DuelBoundary : MonoBehaviour
{
    [Header("Area de juego")]
    public Vector3 center     = new Vector3(-2.5f, 0f, 9.4f);
    public float   width      = 22f;
    public float   depth      = 16f;
    public float   wallHeight = 12f;

    void Awake()
    {
        CreateWall("Wall_Left",   center + new Vector3(-width * 0.5f, wallHeight * 0.5f, 0f),
                   new Vector3(1f, wallHeight, depth));

        CreateWall("Wall_Right",  center + new Vector3(width * 0.5f, wallHeight * 0.5f, 0f),
                   new Vector3(1f, wallHeight, depth));

        CreateWall("Wall_Front",  center + new Vector3(0f, wallHeight * 0.5f, depth * 0.5f),
                   new Vector3(width, wallHeight, 1f));

        CreateWall("Wall_Back",   center + new Vector3(0f, wallHeight * 0.5f, -depth * 0.5f),
                   new Vector3(width, wallHeight, 1f));
    }

    void CreateWall(string wallName, Vector3 position, Vector3 size)
    {
        var go  = new GameObject(wallName);
        go.transform.position = position;
        go.layer = LayerMask.NameToLayer("Default");

        var col      = go.AddComponent<BoxCollider>();
        col.size     = size;
        col.isTrigger = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0f, 1f, 1f, 0.3f);
        Gizmos.DrawCube(center + Vector3.up * wallHeight * 0.5f,
                        new Vector3(width, wallHeight, depth));
        Gizmos.color = new Color(0f, 1f, 1f, 0.8f);
        Gizmos.DrawWireCube(center + Vector3.up * wallHeight * 0.5f,
                            new Vector3(width, wallHeight, depth));
    }
}
