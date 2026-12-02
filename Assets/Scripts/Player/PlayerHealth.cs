using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;

    public TextMeshProUGUI healthText;
    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthText();
    }

    
    void Update()
    {
        
    }

    public void ApplyDamagePlayer(float damageAmount)
    {
        currentHealth -= damageAmount;
        UpdateHealthText();
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Player is dead!");
        
    }
    public void UpdateHealthText()
    {
        healthText.text = currentHealth.ToString();
    }
}
