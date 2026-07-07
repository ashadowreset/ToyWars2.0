using UnityEngine;
using UnityEngine.UI;

public class GameModeButton : MonoBehaviour
{
    public int mode;

    void Start()
    {
        var btn = GetComponent<Button>();
        if (btn != null)
            btn.onClick.AddListener(() =>
                FindFirstObjectByType<GameModeManager>().StartMode(mode));
    }
}
