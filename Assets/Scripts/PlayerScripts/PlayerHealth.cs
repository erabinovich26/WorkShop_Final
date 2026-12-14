using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public RoomExit roomExit;
    public GameObject deathScreen;
    public GameObject playerUI;

    public TMP_Text healthValue;
    public Slider healthBar;
    public int currentHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = PlayerStatsHolder.currentHealth;
        healthBar.maxValue = PlayerStatsHolder.maxHealth;
        healthBar.value = PlayerStatsHolder.currentHealth;
        healthValue.text = (currentHealth + " / " + PlayerStatsHolder.maxHealth);
    }
    

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            TakeDamage(25);
        }
    }

    public void TakeDamage(int amount)
    {
        currentHealth = Mathf.Max(currentHealth - amount, 0);
        healthBar.value = currentHealth;
        healthValue.text = (currentHealth + " / " + PlayerStatsHolder.maxHealth);

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        Time.timeScale = 0;
        playerUI.SetActive(false);
        deathScreen.SetActive(true);
        Debug.Log("dead");
    }

    public void PlayAgain()
    {
        roomExit.ResetPlayerStats();
        Time.timeScale = 1;
        SceneManager.LoadScene("Room1");
    }
    public void TitleScreen()
    {
        roomExit.ResetPlayerStats();
        Debug.Log("To tilte");
        Time.timeScale = 1;
        SceneManager.LoadScene("Room1");
    }
    public void Quit()
    {
        Application.Quit();
    }
}
