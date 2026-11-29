using UnityEngine;

public class ElevatorFallProtection : MonoBehaviour
{
    [SerializeField] private PauseMenuUI pauseMenuUI;
    [SerializeField] private SoundSO teleportSound;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (pauseMenuUI == null)
            return;

        pauseMenuUI.TeleportPlayerToRecoveryPoint();

        if (teleportSound != null)
        {
            AudioManager.Instance.Play2D(teleportSound);
        }
    }
}