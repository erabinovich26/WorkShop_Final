using UnityEditor.EditorTools;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public Slider healthSlider;
    private float currentHealth;

    RoomManager roomManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        roomManager = FindFirstObjectByType<RoomManager>();
        currentHealth = maxHealth;
        healthSlider.maxValue = maxHealth;
        healthSlider.value = currentHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth = Mathf.Max(currentHealth - amount, 0);
        healthSlider.value = currentHealth;

        if(currentHealth <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        roomManager.EnemyDied();
        Destroy(gameObject);
    }
    
}
