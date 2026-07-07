using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DuelManager : MonoBehaviour
{
    [Header("Distancia del arma al player")]
    public float gunDistance = 2.5f;

    [Header("Audio")]
    public AudioClip countdownBeep;
    public AudioClip goClip;

    private PlayerController[] players;
    private AudioSource audioSource;
    private TextMeshProUGUI countdownText;

    IEnumerator Start()
    {
        players = FindObjectsByType<PlayerController>(
            FindObjectsInactive.Exclude, FindObjectsSortMode.None);

        foreach (var p in players)
        {
            p.InputLocked    = true;
            p.ShootingLocked = true;
        }

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake  = false;
        audioSource.spatialBlend = 0f;

        CreateCountdownUI();

        yield return new WaitForSeconds(0.8f);

        if (players.Length >= 2)
        {
            players[0].transform.LookAt(new Vector3(
                players[1].transform.position.x,
                players[0].transform.position.y,
                players[1].transform.position.z));
            players[1].transform.LookAt(new Vector3(
                players[0].transform.position.x,
                players[1].transform.position.y,
                players[0].transform.position.z));
        }

        SpawnAndEquipGuns();

        yield return new WaitForSeconds(0.4f);

        yield return StartCoroutine(Countdown());
    }

    void SpawnAndEquipGuns()
    {
        foreach (var p in players)
        {
            var gun = WeaponSpawner.CreateGunPublic();
            gun.transform.position = p.transform.position;
            p.ForceEquipWeapon(gun);
        }
    }

    IEnumerator Countdown()
    {
        string[] steps  = { "3", "2", "1" };
        Color[]  colors = { Color.white, Color.yellow, Color.red };

        for (int i = 0; i < steps.Length; i++)
        {
            countdownText.text     = steps[i];
            countdownText.color    = colors[i];
            countdownText.fontSize = 180f;

            if (countdownBeep != null) audioSource.PlayOneShot(countdownBeep);

            yield return new WaitForSeconds(1f);
        }

        countdownText.text     = "¡DISPAREN!";
        countdownText.color    = new Color(1f, 0.3f, 0f);
        countdownText.fontSize = 140f;

        if (goClip != null) audioSource.PlayOneShot(goClip);

        foreach (var p in players)
        {
            p.InputLocked    = false;
            p.ShootingLocked = false;
        }

        yield return new WaitForSeconds(1.2f);

        countdownText.gameObject.SetActive(false);
    }

    void CreateCountdownUI()
    {
        var canvasGo = new GameObject("DuelCanvas");
        var canvas   = canvasGo.AddComponent<Canvas>();
        canvas.renderMode   = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        canvasGo.AddComponent<CanvasScaler>().uiScaleMode =
            CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGo.AddComponent<GraphicRaycaster>();

        var textGo = new GameObject("CountdownText");
        textGo.transform.SetParent(canvasGo.transform, false);

        countdownText = textGo.AddComponent<TextMeshProUGUI>();
        countdownText.alignment = TextAlignmentOptions.Center;
        countdownText.fontSize  = 160f;
        countdownText.fontStyle = FontStyles.Bold;
        countdownText.color     = Color.white;
        countdownText.text      = "";

        var rt = textGo.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 0.3f);
        rt.anchorMax = new Vector2(1f, 0.7f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}
