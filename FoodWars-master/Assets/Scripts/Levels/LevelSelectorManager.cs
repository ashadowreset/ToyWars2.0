using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelSelectorManager : MonoBehaviour
{
    [System.Serializable]
    public class LevelData
    {
        public string levelName;
        public string sceneName;
        public Sprite previewSprite;
    }

    [Header("Base de Datos")]
    public LevelData[] allLevels;

    [Header("UI Principal")]
    public Image bigPreviewImage;
    public TextMeshProUGUI levelNameText;

    [Header("Colores de Selección")]
    public Color p1Color = Color.red;
    public Color p2Color = Color.blue;

    private int p1VoteIndex = -1;
    private int p2VoteIndex = -1;
    private bool isVotingFinished = false;
    private float lastVoteTime = -99f;

    void Awake()
    {
        if (UnityEngine.EventSystems.EventSystem.current != null)
            UnityEngine.EventSystems.EventSystem.current.sendNavigationEvents = false;

        if (bigPreviewImage == null) return;

        var rt = bigPreviewImage.rectTransform;
        Vector3 s = rt.localScale;

        if (Mathf.Abs(s.x - s.y) > 0.01f)
        {
            float uniformScale = s.y;
            rt.sizeDelta  = new Vector2(rt.sizeDelta.x * s.x / uniformScale, rt.sizeDelta.y);
            rt.localScale = new Vector3(uniformScale, uniformScale, s.z);
        }

        bigPreviewImage.preserveAspect = true;
    }

    public void OnClickLevel(int index)
    {
        if (isVotingFinished) return;
        if (Time.unscaledTime - lastVoteTime < 0.35f) return;
        lastVoteTime = Time.unscaledTime;

        if (bigPreviewImage != null)
        {
            bigPreviewImage.sprite         = allLevels[index].previewSprite;
            bigPreviewImage.color          = Color.white;
            bigPreviewImage.preserveAspect = true;
        }

        if (levelNameText != null) levelNameText.text = allLevels[index].levelName;

        if (p1VoteIndex == -1)
        {
            p1VoteIndex = index;
        }
        else if (p2VoteIndex == -1)
        {
            p2VoteIndex = index;
            isVotingFinished = true;
            CheckFinalDecision();
        }
    }

    void CheckFinalDecision()
    {
        string sceneToLoad = "";

        if (p1VoteIndex == p2VoteIndex)
        {
            sceneToLoad = allLevels[p1VoteIndex].sceneName;
            if (levelNameText != null)
                levelNameText.text = "AMBOS ELIGIERON " + allLevels[p1VoteIndex].levelName + "!";
        }
        else
        {
            int winnerIndex = (Random.value > 0.5f) ? p1VoteIndex : p2VoteIndex;
            sceneToLoad = allLevels[winnerIndex].sceneName;

            if (levelNameText != null)
                levelNameText.text = "P1: " + allLevels[p1VoteIndex].levelName +
                                     " vs P2: " + allLevels[p2VoteIndex].levelName +
                                     " AZAR ELIGIDO: " + allLevels[winnerIndex].levelName;
        }

        StartCoroutine(DelayedLoad(sceneToLoad));
    }

    System.Collections.IEnumerator DelayedLoad(string sceneName)
    {
        yield return new WaitForSeconds(2.0f);
        SceneManager.LoadScene(sceneName);
    }

    public void RandomMap()
    {
        if (isVotingFinished) return;
        int randomIndex = Random.Range(0, allLevels.Length);
        SceneManager.LoadScene(allLevels[randomIndex].sceneName);
    }
}
