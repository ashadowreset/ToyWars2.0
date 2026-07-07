using UnityEngine;
using TMPro;

public class TextBlink : MonoBehaviour
{
    private TextMeshProUGUI textMesh;
    public float blinkSpeed = 1.5f;

    void Start()
    {
        textMesh = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        float alpha = (Mathf.Sin(Time.time * blinkSpeed) + 1.0f) / 2.0f;
        textMesh.color = new Color(textMesh.color.r, textMesh.color.g, textMesh.color.b, alpha);
    }
}
