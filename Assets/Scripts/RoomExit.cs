using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class RoomExit : MonoBehaviour
{
    public string[] scenes;
    private int easyRew;
    private int hardRew;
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

    [Header("Player stats text-----------------------------------")]

    public TMP_Text healthText;
    public TMP_Text damageMultiText;
    public TMP_Text dashText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player").GetComponent<PlayerHealth>();
        nextRoom = scenes[Random.Range(0,scenes.Length)];

        doorParticles.Stop();
        doorParticles.Clear();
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
        //Debug.Log("RoomEffectsEnabled");
        playerWinParticles.SetActive(true);
        doorParticles.Play();
    }

    public void RoomExitFunction()
    {
        Time.timeScale = 0;
        ActivatePathScreen();
        //UpdatePlayerStats(PlayerStatsHolder.nextReward); // probably not nessesary because this is called down below as well. 
    }

    /*
    void ActivateRewardScreen()
    {
        playerUI.SetActive(false);
        rewardScreen.SetActive(true);
    }
    */

    public void ResetPlayerStats()
    {
        PlayerStatsHolder.maxHealth = 300;
        PlayerStatsHolder.currentHealth = 300;
        PlayerStatsHolder.roomDiffuculty = 0;
        PlayerStatsHolder.maxDashes = 1;
        PlayerStatsHolder.damageMulti = 1;
        PlayerStatsHolder.nextReward = 0;
        PlayerStatsHolder.roomsClearedReal = 0;

    }

    public void ActivatePathScreen()   //button on the reward screen
    {
        UpdatePlayerStats(PlayerStatsHolder.nextReward);

        playerUI.SetActive(false);
        pathScreen.SetActive(true);

        if(PlayerStatsHolder.nextReward <= rewardText.Length)
        {
            rewardText[PlayerStatsHolder.nextReward].SetActive(true); //shows what reward you got. 
        }
        /*
        else // if the next reward is outside of the index. deliberatelly set if i dont want the player to get a reward. 
        {
            //move onto the next lines starting at setting the health text
        }
        */

        healthText.text = "Health: " + PlayerStatsHolder.currentHealth + " / " + PlayerStatsHolder.maxHealth;
        damageMultiText.text = "Damage multiplier: " + PlayerStatsHolder.damageMulti;
        dashText.text = "Number of dashes: " + PlayerStatsHolder.maxDashes;

        easyRew = Random.Range(0, easyRewardText.Length);
        easyRewardText[easyRew].SetActive(true);

        hardRew = Random.Range(0, hardRewardText.Length);
        hardRewardText[hardRew].SetActive(true);

    }

    public void EasyPath()  //button to go to the easy room
    {
        //UpdatePlayerStats(PlayerStatsHolder.nextReward);  // add the rewad of that room to the players stats 

        if (PlayerStatsHolder.easyRoomCounter == 0)
        {
            PlayerStatsHolder.easyRoomCounter++;
        }
        else if (PlayerStatsHolder.easyRoomCounter == 1)
        {
            PlayerStatsHolder.roomDiffuculty += 1;
            PlayerStatsHolder.easyRoomCounter = 0;
        }

        PlayerStatsHolder.nextReward = easyRew;
        PlayerStatsHolder.roomsClearedReal += 1;
        Time.timeScale = 1;
        SceneManager.LoadScene(nextRoom);
    }

    public void HardPath()  // button to go to the hard room
    {
        //UpdatePlayerStats(PlayerStatsHolder.nextReward);  // add the rewad of that room to the players stats 
        PlayerStatsHolder.nextReward = hardRew + easyRewardText.Length;
        PlayerStatsHolder.roomDiffuculty += 1;
        PlayerStatsHolder.roomsClearedReal += 1;
        Time.timeScale = 1;
        SceneManager.LoadScene(nextRoom);
    }

    void UpdatePlayerStats(int reward)
    {
        PlayerStatsHolder.currentHealth = player.currentHealth;

        if (reward == 0) //0 Max health +50
        {
            PlayerStatsHolder.maxHealth += 50;
            PlayerStatsHolder.currentHealth += 50;
        }
        else if (reward == 1) // 1 50% lost health healed
        {
            int difference = PlayerStatsHolder.maxHealth - PlayerStatsHolder.currentHealth;
            int halfDifference = difference / 2;

            PlayerStatsHolder.currentHealth += halfDifference;
        }
        else if (reward == 2) // 3 25% more damage
        {
            PlayerStatsHolder.damageMulti += .25f;
            Debug.Log("damage multi is " + PlayerStatsHolder.damageMulti);
        }
        else if (reward == 3) // 4 Max health +100
        {
            PlayerStatsHolder.maxHealth += 100;
            PlayerStatsHolder.currentHealth += 100;
        }
        else if (reward == 4) // 5 100% lost health healed
        {
            PlayerStatsHolder.currentHealth = PlayerStatsHolder.maxHealth; 
        }
        else if (reward == 5) // 7 50% more damage
        {
            PlayerStatsHolder.damageMulti += .5f;
            Debug.Log("damage multi is " + PlayerStatsHolder.damageMulti);
        }
        else if (reward == 6) // 8 +1 dash
        {
            PlayerStatsHolder.maxDashes += 1;
        }
        else
        {
            Debug.Log("reward not found");
        }
    }
}
