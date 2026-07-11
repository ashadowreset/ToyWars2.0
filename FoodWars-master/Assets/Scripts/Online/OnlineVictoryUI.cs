using Fusion;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OnlineVictoryUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private CanvasGroup victoryCanvasGroup;
    [SerializeField] private TMP_Text winnerText;
    [SerializeField] private Button returnToLobbyButton;

    [Header("References")]
    [SerializeField] private OnlineGameManager gameManager;

    private bool victoryShown;

    private void Awake()
    {
        HideVictory();
        if (returnToLobbyButton != null) returnToLobbyButton.onClick.AddListener(OnReturnToLobbyPressed);
    }

    private void Start()
    {
        if (gameManager == null) gameManager = FindFirstObjectByType<OnlineGameManager>();
    }
    private void Update()
    {
        if (victoryShown) return;
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<OnlineGameManager>();
            return;
        }
        // Todavía no fue inicializado por Fusion
        if (gameManager.Object == null) return;
        if (!gameManager.Object.IsValid) return;
        if (!gameManager.GameEnded) return;
        if (gameManager.WinnerPlayer == PlayerRef.None) return;
        ShowVictory(gameManager.WinnerPlayer);
    }

    private void ShowVictory(PlayerRef winner)
    {
        victoryShown = true;
        if (winnerText != null)
        {
            NetworkRunner runner = gameManager.Runner;
            if (runner != null && runner.LocalPlayer == winner) winnerText.text = "¡VICTORIA!";
            else winnerText.text = "DERROTA";
        }
        if (victoryCanvasGroup != null)
        {
            victoryCanvasGroup.alpha = 1f;
            victoryCanvasGroup.interactable = true;
            victoryCanvasGroup.blocksRaycasts = true;
        }
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private void HideVictory()
    {
        victoryShown = false;
        if (victoryCanvasGroup != null)
        {
            victoryCanvasGroup.alpha = 0f;
            victoryCanvasGroup.interactable = false;
            victoryCanvasGroup.blocksRaycasts = false;
        }
    }

    private void OnReturnToLobbyPressed()
    {
        if (gameManager == null) return;
        gameManager.RequestReturnToLobby();
    }

    private void OnDestroy()
    {
        if (returnToLobbyButton != null) returnToLobbyButton.onClick.RemoveListener(OnReturnToLobbyPressed);
    }
}