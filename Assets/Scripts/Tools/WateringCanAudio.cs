
using UnityEngine;

public class WateringCanAudio : MonoBehaviour
{
    [SerializeField] private WateringCan wateringCan;

    [Header("Sounds")]
    [SerializeField] private SoundSO refillSound;

    private void Awake()
    {
        if (wateringCan == null)
            wateringCan = GetComponent<WateringCan>();

        if (wateringCan == null)
            Debug.LogError($"{name}: WateringCanAudio sem referência ao WateringCan.", this);
    }

    private void OnEnable()
    {
        if (wateringCan == null)
            return;

        wateringCan.WaterRefilled += HandleWaterRefilled;
    }

    private void OnDisable()
    {
        if (wateringCan == null)
            return;

        wateringCan.WaterRefilled -= HandleWaterRefilled;
    }

    private void HandleWaterRefilled()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.Play3D(refillSound, transform.position);
    }
}
