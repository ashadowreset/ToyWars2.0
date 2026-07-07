using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainPanel;
    public GameObject optionsPanel;
    public GameObject creditsPanel;
    public GameObject controlsPanel;

    [Header("Scenes to Load")]
    public string selectorSceneName = "GameModeSelectScene";
    public string gameplaySceneName = "LudmilaScene";

    public void PlayGame()
    {
        SceneManager.LoadScene(selectorSceneName);
    }

    public void OpenControls()
    {
        mainPanel.SetActive(false);
        controlsPanel.SetActive(true);
    }

    public void OpenOptions()
    {
        mainPanel.SetActive(false);
        optionsPanel.SetActive(true);
    }

    public void OpenCredits()
    {
        mainPanel.SetActive(false);
        creditsPanel.SetActive(true);
    }

    public void BackToMain()
    {
        optionsPanel.SetActive(false);
        creditsPanel.SetActive(false);
        controlsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    public void QuitGame()
    {
#if UNITY_WEBGL
            Debug.Log("En WebGL no se puede salir. Cierra la pestaña del navegador.");
#else
        Application.Quit();
#endif
    }
}
