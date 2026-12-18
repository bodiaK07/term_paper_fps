using TMPro;
using UnityEngine;

public class HealthText : MonoBehaviour
{
    [SerializeField] private Health playerHealth;
    [SerializeField] private TMP_Text healthText;

    private void Awake()
    {
        if (healthText == null) healthText = GetComponent<TMP_Text>();

        if (playerHealth == null || healthText == null)
        {
            enabled = false;
        }
    }

    private void LateUpdate()
    {
        if (playerHealth == null || healthText == null) return;
        healthText.text = $"{playerHealth.CurrentHealth:0.#}/{playerHealth.MaxHealth:0.#}";
    }
}
