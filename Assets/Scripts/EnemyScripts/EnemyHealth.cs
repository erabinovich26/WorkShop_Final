using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    public GameObject damageNumPrefab;

    public float maxHealth;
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
        GameObject damageNum = Instantiate(damageNumPrefab, transform.position + (Vector3.up * 2), Quaternion.identity);
        damageNum.GetComponentInChildren<TextMeshProUGUI>().text = Mathf.RoundToInt(amount).ToString();
        
        //Debug.Log("i took " + amount + " damage");

        if(currentHealth <= 0f)
        {
            Die();
        }
    }

    public void Die()
    {
        roomManager.EnemyDied();
        Destroy(gameObject);
    }
    
}
