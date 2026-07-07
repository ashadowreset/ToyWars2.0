using UnityEngine;

public class DuelCameraSetup : MonoBehaviour
{
    public Transform spawnPoint1;
    public Transform spawnPoint2;
    public float sideDistance = 20f;
    public float height       = 14f;

    void Start()
    {
        if (spawnPoint1 == null || spawnPoint2 == null) return;

        Vector3 mid = (spawnPoint1.position + spawnPoint2.position) * 0.5f;
        Vector3 facing = (spawnPoint2.position - spawnPoint1.position).normalized;
        Vector3 side = Vector3.Cross(facing, Vector3.up).normalized;

        transform.position = mid + side * sideDistance + Vector3.up * height;
        transform.LookAt(mid + Vector3.up * 1.2f);
    }
}
