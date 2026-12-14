using UnityEngine;
using UnityEngine.SceneManagement;

public class RoomExit : MonoBehaviour
{
    public string[] scenes;
    public string[] easyRewards;
    private int easyRew;
    private int hardRew;
    public string[] hardRewards;
    public string nextRoom;
    public bool hasClearedRoom = false;

    public ParticleSystem doorParticles;
    public GameObject playerWinParticles;
    
    private PlayerHealth player;
    public GameObject rewardScreen;
    public GameObject pathScreen;
    public GameObject playerUI;

    [Header("Reward text-----------------------------------------")]

    public GameObject[] rewardText;

    [Header("Easy reward text------------------------------------")]

    public GameObject[] easyRewardText;

    [Header("Hard reward text------------------------------------")]

    public GameObject[] hardRewardText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player").GetComponent<PlayerHealth>();
        nextRoom = scenes[Random.Range(0,scenes.Length)];

        doorParticles.Stop();
        doorParticles.Clear();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && hasClearedRoom)
        {
            RoomExitFunction();
        }
    }

    public void RoomEffectsEnabled()
    {
        Debug.Log("RoomEffectsEnabled");
        playerWinParticles.SetActive(true);
        doorParticles.Play();
    }

    public void RoomExitFunction()
    {
        Time.timeScale = 0;
        ActivateRewardScreen();
        rewardText[PlayerStatsHolder.nextReward].SetActive(true);
        //UpdatePlayerStats(PlayerStatsHolder.nextReward); // probably not nessesary because this is called down below as well. 
    }

    void ActivateRewardScreen()
    {
        playerUI.SetActive(false);
        rewardScreen.SetActive(true);
    }

    public void ResetPlayerStats()
    {
        PlayerStatsHolder.maxHealth = 300;
        PlayerStatsHolder.currentHealth = 300;
        PlayerStatsHolder.roomsCleared = 0;
        PlayerStatsHolder.maxDashes = 1;
        PlayerStatsHolder.damageMulti = 1;
        PlayerStatsHolder.nextReward = 0;

    }

    public void ActivatePathScreen()   //button on the reward screen
    {
        rewardScreen.SetActive(false);
        pathScreen.SetActive(true);

        easyRew = Random.Range(0, easyRewardText.Length);
        easyRewardText[easyRew].SetActive(true);

        hardRew = Random.Range(0, hardRewardText.Length);
        hardRewardText[hardRew].SetActive(true);

    }

    public void EasyPath()  //button to go to the easy room
    {
        UpdatePlayerStats(PlayerStatsHolder.nextReward);  // add the rewad of that room to the players stats 
        PlayerStatsHolder.nextReward = easyRew;
        Time.timeScale = 1;
        SceneManager.LoadScene(nextRoom);
    }

    public void HardPath()  // button to go to the hard room
    {
        UpdatePlayerStats(PlayerStatsHolder.nextReward);  // add the rewad of that room to the players stats 
        PlayerStatsHolder.nextReward = hardRew + easyRewardText.Length;
        PlayerStatsHolder.roomsCleared += 1;
        Time.timeScale = 1;
        SceneManager.LoadScene(nextRoom);
    }

    void UpdatePlayerStats(int reward)
    {
        PlayerStatsHolder.currentHealth = player.currentHealth;

        if (reward == 0) //0 Max health +50
        {
            PlayerStatsHolder.maxHealth += 50;
        }
        else if (reward == 1) // 1 50% lost health healed
        {
            int difference = PlayerStatsHolder.maxHealth - PlayerStatsHolder.currentHealth;
            int halfDifference = difference / 2;

            PlayerStatsHolder.currentHealth += halfDifference;
        }
        else if (reward == 2) // 2 25% lost health healed, and max health +25
        {

            int difference = PlayerStatsHolder.maxHealth - PlayerStatsHolder.currentHealth;
            int quarterDifference = difference / 4;

            PlayerStatsHolder.maxHealth += 25;
            PlayerStatsHolder.currentHealth += quarterDifference;
        }
        else if (reward == 3) // 3 25% more damage
        {
            PlayerStatsHolder.damageMulti *= 1.25f;
        }
        else if (reward == 4) // 4 Max health +100
        {
            PlayerStatsHolder.maxHealth += 100;
        }
        else if (reward == 5) // 5 100% lost health healed
        {
            PlayerStatsHolder.currentHealth = PlayerStatsHolder.maxHealth; 
        }
        else if (reward == 6) // 6 50% lost health healed, and max health +50
        {

            int difference = PlayerStatsHolder.maxHealth - PlayerStatsHolder.currentHealth;
            int halfDifference = difference / 2;

            PlayerStatsHolder.maxHealth += 50;
            PlayerStatsHolder.currentHealth += halfDifference;
        }
        else if (reward == 7) // 7 50% more damage
        {
            PlayerStatsHolder.damageMulti *= 1.5f;
        }
        else if (reward == 8) // 8 +1 dash
        {
            PlayerStatsHolder.maxDashes += 1;
        }
        else
        {
            Debug.Log("reward not found");
        }
    }
}
