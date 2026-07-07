using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisappearingPlatformManager : MonoBehaviour
{
    [Header("Plataformas (arrastrá los 4 Ground aquí)")]
    public GameObject[] platforms;

    [Header("Ciclo")]
    public float cycleInterval = 6f;
    public float hideDuration  = 3f;
    public int   flashCount    = 3;
    public float flashSpeed    = 0.12f;

    [Header("Dificultad progresiva")]
    public float timeToLevel2 = 15f;
    public float timeToLevel3 = 10f;

    private int  difficulty = 1;
    private bool running    = false;

    void Start()
    {
        if (platforms == null || platforms.Length == 0)
        {
            var list = new System.Collections.Generic.List<GameObject>();
            for (int i = 0; i < 10; i++)
            {
                string n = i == 0 ? "Ground" : $"Ground ({i})";
                var go = GameObject.Find(n);
                if (go != null) list.Add(go);
            }
            platforms = list.ToArray();
        }
    }

    public void StartSequence()
    {
        if (running) return;
        running = true;
        StartCoroutine(DifficultyRamp());
        StartCoroutine(CycleLoop());
    }

    IEnumerator DifficultyRamp()
    {
        yield return new WaitForSeconds(timeToLevel2);
        difficulty = 2;

        yield return new WaitForSeconds(timeToLevel3);
        difficulty = 3;
    }

    IEnumerator CycleLoop()
    {
        while (running)
        {
            yield return new WaitForSeconds(cycleInterval);
            yield return StartCoroutine(DisappearCycle());
        }
    }

    IEnumerator DisappearCycle()
    {
        List<int> available = new List<int>();
        for (int i = 0; i < platforms.Length; i++)
            if (platforms[i] != null && platforms[i].activeSelf)
                available.Add(i);

        int n = Mathf.Min(difficulty, available.Count - 1);
        if (n <= 0) yield break;

        List<int> chosen = new List<int>();
        while (chosen.Count < n && available.Count > 0)
        {
            int pick = Random.Range(0, available.Count);
            chosen.Add(available[pick]);
            available.RemoveAt(pick);
        }

        var renderersList  = new List<Renderer[]>();
        var originalColors = new List<Color[]>();
        foreach (int idx in chosen)
        {
            var rends = platforms[idx].GetComponentsInChildren<Renderer>();
            renderersList.Add(rends);
            Color[] cols = new Color[rends.Length];
            for (int j = 0; j < rends.Length; j++)
                cols[j] = rends[j].material.color;
            originalColors.Add(cols);
        }

        for (int f = 0; f < flashCount; f++)
        {
            for (int i = 0; i < renderersList.Count; i++)
                foreach (var r in renderersList[i])
                    r.material.color = Color.red;

            yield return new WaitForSeconds(flashSpeed);

            for (int i = 0; i < renderersList.Count; i++)
                for (int j = 0; j < renderersList[i].Length; j++)
                    renderersList[i][j].material.color = originalColors[i][j];

            yield return new WaitForSeconds(flashSpeed);
        }

        foreach (int idx in chosen)
            platforms[idx].SetActive(false);

        yield return new WaitForSeconds(hideDuration);

        foreach (int idx in chosen)
            if (platforms[idx] != null)
                platforms[idx].SetActive(true);
    }
}
