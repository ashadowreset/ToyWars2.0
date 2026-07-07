using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ResolutionManager : MonoBehaviour
{
    public TextMeshProUGUI resolutionLabel;

    static readonly (int w, int h, string label)[] Resolutions =
    {
        (1280,  720,  "1280 x 720  (HD)"),
        (1600,  900,  "1600 x 900"),
        (1920, 1080,  "1920 x 1080  (Full HD)"),
        (2560, 1080,  "2560 x 1080  (Ultrawide)"),
        (2560, 1440,  "2560 x 1440  (2K / QHD)"),
    };

    private int currentIndex;

    void Start()
    {
#if UNITY_WEBGL
            if (resolutionLabel != null) resolutionLabel.text = "Resolución Automática (Web)";
#else
        currentIndex = PlayerPrefs.GetInt("ResolutionIndex", 2);
        UpdateLabel();
#endif
    }

    public void Next()
    {
#if !UNITY_WEBGL
        currentIndex = (currentIndex + 1) % Resolutions.Length;
        Apply();
#endif
    }

    public void Prev()
    {
#if !UNITY_WEBGL
        currentIndex = (currentIndex - 1 + Resolutions.Length) % Resolutions.Length;
        Apply();
#endif
    }

    void Apply()
    {
#if !UNITY_WEBGL
        var r = Resolutions[currentIndex];
        Screen.SetResolution(r.w, r.h, Screen.fullScreen);
        PlayerPrefs.SetInt("ResolutionIndex", currentIndex);
        PlayerPrefs.Save();
        UpdateLabel();
#endif
    }

    void UpdateLabel()
    {
        if (resolutionLabel != null)
            resolutionLabel.text = Resolutions[currentIndex].label;
    }
}
