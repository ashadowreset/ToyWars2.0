using System.Collections;
using UnityEngine;

public class LevelPlayerModifier : MonoBehaviour
{
    public float moveForce = 145f;
    public float maxSpeed  = 14f;

    IEnumerator Start()
    {
        yield return null;
        yield return null;

        foreach (var p in FindObjectsByType<PlayerController>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
        {
            p.moveForce = moveForce;
            p.maxSpeed  = maxSpeed;
        }
    }
}
