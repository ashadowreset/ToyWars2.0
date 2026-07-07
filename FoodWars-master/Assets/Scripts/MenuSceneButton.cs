using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuSceneButton : MonoBehaviour
{
    public string targetScene;

    void Start()
    {
        var btn = GetComponent<Button>();
        if (btn != null)
            btn.onClick.AddListener(() => SceneManager.LoadScene(targetScene));
    }
}
