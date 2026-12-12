using UnityEditor.Build.Content;
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    [Header("Enemies")]
    public GameObject enemy1;
    public GameObject enemy2;

    [Header("Wave variables")]
    public int enemiesLeft;
    public int waveAmount;
    private int enemyAmount; 

    void Start()
    {
        enemiesLeft = 0;
        enemyAmount = PlayerStatsHolder.roomsCleared + Random.Range(1,4);
        waveAmount = PlayerStatsHolder.roomsCleared + 1; // basically the number of waves
        SpawnWave();
    }

    public void SpawnWave()
    {
        if (enemiesLeft == 0 && waveAmount > 0)
        {
            int budget = enemyAmount; 

            while (budget > 0)
            {
                int type = Random.Range(1, 3);

                if (type == 2 && budget < 2) 
                {
                    type = 1; 
                }

                if (type == 1)
                {
                    SpawnEnemy1();
                    enemyAmount -= 1;
                }

                else if (type == 2)
                {
                    SpawnEnemy2();
                    enemyAmount -= 2;
                }
            }

            waveAmount -= 1;
        }
    }
    public void RegisterEnemy()
    {
        Debug.Log("new enemy");
        enemiesLeft++;
    }

    public void EnemyDied()
    {
        enemiesLeft--;
    }

    public void SpawnEnemy1()
    {
        enemiesLeft++;
        Debug.Log("Enemy1");
    }
    public void SpawnEnemy2()
    {
        enemiesLeft--;
        Debug.Log("Enemy2");
    }
}
