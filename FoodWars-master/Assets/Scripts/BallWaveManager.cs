using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallWaveManager : MonoBehaviour
{
    [Header("Pelotas (se auto-cargan de Resources/Prefabs/Balls)")]
    public GameObject[] ballPrefabs;

    [Header("Arena")]
    public float spawnX      = 18f;
    public float ballY       = 1.8f;
    public float[] laneZ     = { -4f, 0f, 4f };

    [Header("Velocidades")]
    public float normalSpeed = 9f;
    public float fastSpeed   = 16f;

    [Header("Tiempos")]
    public float waveDuration     = 5f;
    public float spawnInterval    = 2f;
    public float patternInterval  = 1.8f;

    private float   _timer      = 0f;
    private int     _phase      = 1;
    private bool    _gameOver   = false;

    private static readonly string[] RandomPatterns =
    {
        "aab", "baa", "aba", "bab",
        "aA",  "bB",  "abA", "baB",
        "aaa", "bbb", "ab",  "ba",
        "aBb", "bAa", "AAb", "BBa"
    };

    void Start()
    {
        var roller = FindFirstObjectByType<RollingObjectSpawner>();
        if (roller != null) roller.gameObject.SetActive(false);

        if (ballPrefabs == null || ballPrefabs.Length == 0)
            ballPrefabs = Resources.LoadAll<GameObject>("Prefabs/Balls");

        StartCoroutine(RunGame());
    }

    IEnumerator RunGame()
    {
        yield return new WaitForSeconds(2f);

        yield return RunPhase(1, 1);
        yield return RunPhase(2, 2);
        yield return RunPhase(3, 3);

        while (!_gameOver)
            yield return RunRandomPattern();
    }

    IEnumerator RunPhase(int phase, int ballCount)
    {
        float end = Time.time + waveDuration;
        while (Time.time < end && !_gameOver)
        {
            SpawnBalls(ballCount);
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    IEnumerator RunRandomPattern()
    {
        string pattern = RandomPatterns[Random.Range(0, RandomPatterns.Length)];

        List<int> usedLanes = new List<int>();

        foreach (char c in pattern)
        {
            int lane = PickUnusedLane(usedLanes);
            usedLanes.Add(lane);

            bool goLeft  = (c == 'a' || c == 'A');
            float speed  = char.IsUpper(c) ? fastSpeed : normalSpeed;
            SpawnOneBall(lane, goLeft, speed);
        }

        float wait = Random.Range(patternInterval * 0.7f, patternInterval * 1.3f);
        yield return new WaitForSeconds(wait);
    }

    void SpawnBalls(int count)
    {
        List<int> usedLanes = new List<int>();
        for (int i = 0; i < count; i++)
        {
            int lane = PickUnusedLane(usedLanes);
            usedLanes.Add(lane);
            bool goLeft = (Random.value > 0.5f);
            SpawnOneBall(lane, goLeft, normalSpeed);
        }
    }

    void SpawnOneBall(int laneIndex, bool goLeft, float speed)
    {
        if (ballPrefabs == null || ballPrefabs.Length == 0) return;

        float z     = laneIndex < laneZ.Length ? laneZ[laneIndex] : 0f;
        float startX = goLeft ? spawnX : -spawnX;
        Vector3 pos = new Vector3(startX, ballY, z);
        Vector3 dir = goLeft ? Vector3.left : Vector3.right;

        GameObject prefab = ballPrefabs[Random.Range(0, ballPrefabs.Length)];
        GameObject ball   = Instantiate(prefab, pos, Quaternion.identity);

        var rb = ball.GetComponent<RollingBall>();
        if (rb == null) rb = ball.AddComponent<RollingBall>();
        rb.speed     = speed;
        rb.direction = dir;
        rb.lifetime  = (spawnX * 2f) / speed + 1f;
    }

    int PickUnusedLane(List<int> used)
    {
        List<int> available = new List<int>();
        for (int i = 0; i < laneZ.Length; i++)
            if (!used.Contains(i)) available.Add(i);

        if (available.Count == 0)
            return Random.Range(0, laneZ.Length);

        return available[Random.Range(0, available.Count)];
    }

    public void OnGameOver() => _gameOver = true;
}
