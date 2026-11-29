
using UnityEngine;
using UnityEngine.UI;

public class PauseMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button mainMenuButton;

    [Header("Stuck Recovery")]
    [SerializeField] private Button stuckButton;
    [SerializeField] private Transform recoveryPoint;
    [SerializeField] private Transform player;

    private void Start()
    {
        pausePanel.SetActive(false);

        resumeButton.onClick.AddListener(() => GameManager.Instance.Resume());
        mainMenuButton.onClick.AddListener(() => GameManager.Instance.QuitToMainMenu());

        stuckButton.onClick.AddListener(TeleportPlayerToRecoveryPoint);

        GameManager.Instance.OnPauseChanged += HandlePauseChanged;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnPauseChanged -= HandlePauseChanged;

        resumeButton.onClick.RemoveAllListeners();
        mainMenuButton.onClick.RemoveAllListeners();
        stuckButton.onClick.RemoveAllListeners();
    }

    private void HandlePauseChanged(bool paused)
    {
        pausePanel.SetActive(paused);
    }

    // teleports the player to a predefined position in case they get stuck
    public void TeleportPlayerToRecoveryPoint()
    {
        if (player == null || recoveryPoint == null)
            return;

        player.position = recoveryPoint.position;
        player.rotation = recoveryPoint.rotation;
    }
}
