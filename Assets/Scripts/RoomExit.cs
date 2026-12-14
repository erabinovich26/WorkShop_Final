using UnityEngine;
using UnityEngine.SceneManagement;

public class RoomExit : MonoBehaviour
{
    public string[] scenes;
    public string nextRoom;

    private PlayerHealth player;
    public GameObject rewardScreen;
    public GameObject pathScreen;
    public GameObject playerUI;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player").GetComponent<PlayerHealth>();
        nextRoom = scenes[Random.Range(0,scenes.Length)];
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void RoomExitFunction()
    {
        Time.timeScale = 0;
        ActivateRewardScreen();
        UpdatePlayerStats();
    }

    void ActivateRewardScreen()
    {
        playerUI.SetActive(false);
        rewardScreen.SetActive(true);
    }

    void UpdatePlayerStats()
    {
        PlayerStatsHolder.currentHealth = player.currentHealth;
    }

    public void ResetPlayerStats()
    {
        PlayerStatsHolder.maxHealth = 300;
        PlayerStatsHolder.currentHealth = 300;
    }

    public void ActivatePathScreen()   //button on the reward screen
    {
        rewardScreen.SetActive(false);
        pathScreen.SetActive(true);
    }

    public void EasyPath()  //button for the easy room
    {
        UpdatePlayerStats();
        Time.timeScale = 1;
        SceneManager.LoadScene(nextRoom);
    }

    public void HardPath()  // button for the hard room
    {
        UpdatePlayerStats();
        PlayerStatsHolder.roomsCleared += 1;
        Time.timeScale = 1;
        SceneManager.LoadScene(nextRoom);
    }
}
