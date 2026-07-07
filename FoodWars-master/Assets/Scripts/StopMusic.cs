using UnityEngine;

public class StopMusic : MonoBehaviour
{
    void Start()
    {
        if (FindObjectOfType<MusicManager>() != null)
        {
            FindObjectOfType<MusicManager>().GetComponent<AudioSource>().Stop();
        }
    }
}
