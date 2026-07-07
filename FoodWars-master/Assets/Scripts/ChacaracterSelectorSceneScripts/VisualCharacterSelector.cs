using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class VisualCharacterSelector : MonoBehaviour
{
    [System.Serializable]
    public class CharacterEntry
    {
        public string name;
        public GameObject prefab;
    }

    [Header("Base de Datos")]
    public CharacterEntry[] characterDatabase;

    [Header("Configuracion UI")]
    public GameObject buttonPrefab;
    public Transform gridContainer;

    [Header("Contenedores Vista Previa")]
    public Transform p1SpawnPoint;
    public Transform p2SpawnPoint;

    [Header("UI Textos y Botones")]
    public TextMeshProUGUI p1NameText;
    public TextMeshProUGUI p2NameText;
    public Button playButton;

    [Header("Podios")]
    public Image  p1Podium;
    public Image  p2Podium;
    public Sprite preselectedPodium;
    public Sprite selectedPodium;

    [Header("Navegacion")]
    public string backSceneName = "GameModeSelectScene";

    private int p1Index = -1, p2Index = -1;
    private bool vsAI;
    private GameObject p1Obj, p2Obj;

    void Start()
    {
        vsAI = PlayerPrefs.GetInt("VSAIMode", 0) == 1;
        if (playButton != null) playButton.interactable = false;
        if (vsAI && p2NameText != null) p2NameText.text = "IA: ?";

        SetPodium(p1Podium, false);
        SetPodium(p2Podium, false);

        GenerateVisualGrid();
    }

    void GenerateVisualGrid()
    {
        foreach (Transform child in gridContainer) { Destroy(child.gameObject); }

        for (int i = 0; i < characterDatabase.Length; i++)
        {
            int index = i;
            GameObject btn = Instantiate(buttonPrefab, gridContainer);

            Transform iconPoint = btn.transform.Find("IconPoint");
            if (iconPoint != null)
            {
                GameObject miniMe = Instantiate(characterDatabase[i].prefab, iconPoint);
                miniMe.transform.localPosition = Vector3.zero;
                miniMe.transform.localScale = characterDatabase[i].prefab.transform.localScale;

                if (miniMe.TryGetComponent<Rigidbody>(out var rb))
                {
                    rb.isKinematic = true;
                    rb.useGravity = false;
                }
                if (miniMe.TryGetComponent<PlayerController>(out var pc)) Destroy(pc);
            }

            btn.GetComponent<Button>().onClick.AddListener(() => SelectCharacter(index));
        }
    }

    void SelectCharacter(int index)
    {
        int playerID = GamepadCursorManager.GetClickingPlayer();

        if (playerID == 1)
        {
            p1Index = index;
            UpdatePreview(ref p1Obj, p1SpawnPoint, index, p1NameText, "P1: ");
            SetPodium(p1Podium, true);

            if (vsAI)
            {
                p2Index = Random.Range(0, characterDatabase.Length);
                UpdatePreview(ref p2Obj, p2SpawnPoint, p2Index, p2NameText, "IA: ");
                SetPodium(p2Podium, true);
            }
        }
        else if (playerID == 2 && !vsAI)
        {
            p2Index = index;
            UpdatePreview(ref p2Obj, p2SpawnPoint, index, p2NameText, "P2: ");
            SetPodium(p2Podium, true);
        }

        if (playButton != null)
        {
            playButton.interactable = (p1Index != -1 && (p2Index != -1 || vsAI));
        }
    }

    void UpdatePreview(ref GameObject currentObj, Transform spawn, int index, TextMeshProUGUI text, string prefix)
    {
        if (currentObj != null) Destroy(currentObj);

        currentObj = Instantiate(characterDatabase[index].prefab, spawn);
        currentObj.transform.localPosition = Vector3.zero;
        currentObj.transform.localScale = characterDatabase[index].prefab.transform.localScale;

        if (currentObj.TryGetComponent<Rigidbody>(out var rb))
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        if (text != null) text.text = prefix + characterDatabase[index].name;
    }

    public void ResetSelection()
    {
        p1Index = -1; p2Index = -1;
        if (p1Obj != null) Destroy(p1Obj);
        if (p2Obj != null) Destroy(p2Obj);
        if (p1NameText != null) p1NameText.text = "Player 1";
        if (p2NameText != null) p2NameText.text = vsAI ? "IA: ?" : "Player 2";
        if (playButton != null) playButton.interactable = false;

        SetPodium(p1Podium, false);
        SetPodium(p2Podium, false);
    }

    void SetPodium(Image podium, bool selected)
    {
        if (podium == null) return;
        Sprite spr = selected ? selectedPodium : preselectedPodium;
        if (spr != null) podium.sprite = spr;
    }

    public void StartGame()
    {
        PlayerPrefs.SetInt("P1_AssetIndex", p1Index);
        PlayerPrefs.SetInt("P2_AssetIndex", p2Index);
        PlayerPrefs.Save();

        if (PlayerPrefs.GetInt("GameMode", 0) == 2)
        {
            PlayerPrefs.SetInt("TournamentLevel", 0);
            PlayerPrefs.SetInt("TournamentWins_P1", 0);
            PlayerPrefs.SetInt("TournamentWins_P2", 0);
            PlayerPrefs.Save();
            SceneManager.LoadScene("Level1_Habitacion");
        }
        else
        {
            SceneManager.LoadScene("LevelSelector");
        }
    }

    public void GoBack()
    {
        SceneManager.LoadScene(backSceneName);
    }
}
