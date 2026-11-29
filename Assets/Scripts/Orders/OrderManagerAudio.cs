
using UnityEngine;

public class OrderManagerAudio : MonoBehaviour
{
    [SerializeField] private OrderManager orderManager;

    [Header("Sounds")]
    [SerializeField] private SoundSO orderCompletedSound;

    private void Awake()
    {
        if (orderManager == null)
            orderManager = GetComponent<OrderManager>();

        if (orderManager == null)
            Debug.LogError($"{name}: OrderManagerAudio sem referência ao OrderManager.", this);
    }

    private void OnEnable()
    {
        if (orderManager == null)
            return;

        orderManager.OnOrderCompleted += HandleOrderCompleted;
    }

    private void OnDisable()
    {
        if (orderManager == null)
            return;

        orderManager.OnOrderCompleted -= HandleOrderCompleted;
    }

    private void HandleOrderCompleted()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.Play2D(orderCompletedSound);
    }
}
