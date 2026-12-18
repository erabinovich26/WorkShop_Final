using TMPro;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    //public PlayerMovement playerMovement;
    public GameObject projectileParticles;
    public RoomExit roomExit;
    public GameObject deathScreen;
    public GameObject playerUI;

    public TMP_Text healthValue;
    public Slider healthBar;
    public int currentHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Renderer objectRenderer = GetComponent<Renderer>();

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

        else if (other.CompareTag("Projectile"))
        {
            TakeDamage(25);
            Instantiate(projectileParticles, other.transform.position, Quaternion.identity);
            Destroy(other.gameObject);
        }
    }

    public void TakeDamage(int amount)
    {
        /*
        if(playerMovement.PlayerMovement.PlayerState == playerMovement.PlayerState.Dash)
        {
            return;
        }
        */
        StartCoroutine(DamageFlash());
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
        SceneManager.LoadScene(0);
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

    public void Resume()
    {
        Time.timeScale = 1;
    }

    IEnumerator DamageFlash()
    {
        Renderer objectRenderer = GetComponent<MeshRenderer>();

        Debug.Log("changing color");
        objectRenderer.material.color = Color.red;

        yield return new WaitForSeconds(.1f);

        Debug.Log("changing back to white");
        objectRenderer.material.color = Color.white;
    }
}
