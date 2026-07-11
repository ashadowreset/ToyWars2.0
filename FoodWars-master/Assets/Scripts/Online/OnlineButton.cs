using UnityEngine;
using UnityEngine.SceneManagement;

public class OnlineButton : MonoBehaviour
{
    private string onlineLobbySceneName = "OnlineLobby";
    public void GoToOnlineLobby()
    {
        SceneManager.LoadScene(onlineLobbySceneName);
    }
}
