using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class WinScreenManager : MonoBehaviour
{
    public TextMeshProUGUI winnerText;
    public GameObject firstPlaceVisual;
    public string mainMenuSceneName = "Main Scene";
    public string nextLevelSceneName = "Level1";

    void Start()
    {
        int winner = PlayerPrefs.GetInt("Winner", 1);

        if (winnerText != null)
        {
            winnerText.text = "JUGADOR " + winner + " GANO LA PARTIDA!";
        }

    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void NextLevel()
    {
        SceneManager.LoadScene(nextLevelSceneName);
    }
}
