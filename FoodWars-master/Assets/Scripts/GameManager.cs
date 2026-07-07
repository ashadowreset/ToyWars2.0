using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private Health p1Health;
    private Health p2Health;
    private bool gameEnded = false;
    private float timer = 0f;

    void OnEnable()
    {
        Health.OnPlayerDied += HandlePlayerDeath;
    }

    void OnDisable()
    {
        Health.OnPlayerDied -= HandlePlayerDeath;
    }

    void Update()
    {
        if (gameEnded) return;

        timer += Time.deltaTime;
        if (timer < 2.0f) return;

        if (p1Health == null || p2Health == null)
        {
            FindPlayers();
            return;
        }

        // Ya no hay más comprobación de currentHealth
    }

    void FindPlayers()
    {
        var players = FindObjectsByType<PlayerController>(
            FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        foreach (var p in players)
        {
            if (p.isPlayer1) p1Health = p.GetComponent<Health>();
            else             p2Health = p.GetComponent<Health>();
        }
    }

    void HandlePlayerDeath(Health deadPlayer)
    {
        if (gameEnded)
            return;

        PlayerController player = deadPlayer.GetComponent<PlayerController>();

        if (player == null)
        {
            Debug.LogError("El jugador muerto no tiene PlayerController.");
            return;
        }

        int winner = player.isPlayer1 ? 2 : 1;

        Debug.Log("Evento de muerte recibido. Gana P" + winner);

        EndGame(winner);
    }

    void EndGame(int winnerNumber)
    {
        if (gameEnded) return;

        gameEnded = true;
        PlayerPrefs.SetInt("Winner", winnerNumber);

        if (PlayerPrefs.GetInt("GameMode", 0) == 2)
        {
            string winKey = "TournamentWins_P" + winnerNumber;
            PlayerPrefs.SetInt(winKey, PlayerPrefs.GetInt(winKey, 0) + 1);

            int nextLevel = PlayerPrefs.GetInt("TournamentLevel", 0) + 1;
            PlayerPrefs.SetInt("TournamentLevel", nextLevel);
            PlayerPrefs.Save();

            string[] levels = {
                "Level1_Habitacion", "Level2_MarPlatform", "Level3_Jardin",
                "Level4_Desierto", "Level5"
            };

            if (nextLevel < levels.Length)
            {
                SceneManager.LoadScene(levels[nextLevel]);
            }
            else
            {
                int p1Wins = PlayerPrefs.GetInt("TournamentWins_P1", 0);
                int p2Wins = PlayerPrefs.GetInt("TournamentWins_P2", 0);
                PlayerPrefs.SetInt("Winner", p1Wins >= p2Wins ? 1 : 2);
                PlayerPrefs.SetInt("TournamentLevel", 0);
                PlayerPrefs.SetInt("TournamentWins_P1", 0);
                PlayerPrefs.SetInt("TournamentWins_P2", 0);
                PlayerPrefs.Save();
                SceneManager.LoadScene("VictoryScreen");
            }
        }
        else
        {
            PlayerPrefs.Save();
            SceneManager.LoadScene("VictoryScreen");
        }
    }
}
