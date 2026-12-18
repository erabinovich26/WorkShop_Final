using UnityEngine;
using UnityEngine.AI;

public class RoomManager : MonoBehaviour
{
    public RoomExit door;

    [Header("Enemies")]
    public GameObject enemy1;
    public GameObject enemy2;
    public GameObject enemy3;

    public GameObject enemySpawnParticles;

    [Header("Wave variables")]
    public int enemiesLeft;
    public int waveAmount;
    public int enemyAmount;
    public float spawnRadius;

    void Start()
    {
        //Debug.Log("room Diffuculty: " + PlayerStatsHolder.roomDiffuculty);
        //Debug.Log("easy Room Counter: " + PlayerStatsHolder.easyRoomCounter); // give me diffuculty variables 
        //Debug.Log("rooms Cleared Real: " + PlayerStatsHolder.roomsClearedReal);

        enemiesLeft = 0;
        enemyAmount = PlayerStatsHolder.roomDiffuculty + Random.Range(1,2);
        waveAmount = Mathf.Min(PlayerStatsHolder.roomDiffuculty + 1, 3); // basically the number of waves. max of 3
        
        if(PlayerStatsHolder.roomsClearedReal == 0)
        {
            RoomComplete();
        }
        else
        {
            SpawnWave();
        } 
    }

    public void SpawnWave()
    {
        var tri = UnityEngine.AI.NavMesh.CalculateTriangulation();
        //Debug.Log($"Verts: {tri.vertices.Length}, Indices: {tri.indices.Length}");

        if (enemiesLeft == 0 && waveAmount > 0)
        {
            int budget = enemyAmount; 

            while (budget > 0)
            {
                int type = Random.Range(1, 4);

                if (type == 3 && budget < 3)
                {
                    type = Random.Range(1, 3);
                }

                if (type == 2 && budget < 2) 
                {
                    type = 1; 
                }

                if (type == 1)
                {
                    SpawnEnemy1();
                    budget -= 1;
                }

                else if (type == 2)
                {
                    SpawnEnemy2();
                    budget -= 2;
                }

                else if (type == 3)
                {
                    SpawnEnemy3();
                    budget -= 2;
                }
            }

            waveAmount -= 1;
        }
    }
    public void RegisterEnemy()
    {
        //Debug.Log("new enemy");
        enemiesLeft++;
    }

    public void EnemyDied()
    {
        enemiesLeft--;

        if(enemiesLeft > 0)
        {
            return;
        }

        else if (enemiesLeft <= 0 && waveAmount > 0)
        {
            SpawnWave();
        }

        else
        {
            RoomComplete();
        }
    }

    public void SpawnEnemy1()
    {
        Vector3 pos = RandomNavMeshPoint(transform.position, spawnRadius);
        Instantiate(enemy1, pos, Quaternion.identity);
        Instantiate(enemySpawnParticles, pos, Quaternion.Euler(270, 0, 0));
        enemiesLeft++;
        //Debug.Log("Enemy1");
    }
    public void SpawnEnemy2()
    {
        Vector3 pos = RandomNavMeshPoint(transform.position, spawnRadius);
        Instantiate(enemy2, pos, Quaternion.identity);
        Instantiate(enemySpawnParticles, pos, Quaternion.Euler(270, 0, 0));
        enemiesLeft++;
        //Debug.Log("Enemy2");
    }

    public void SpawnEnemy3()
    {
        Vector3 pos = RandomNavMeshPoint(transform.position, spawnRadius);
        Instantiate(enemy3, pos, Quaternion.identity);
        Instantiate(enemySpawnParticles, pos, Quaternion.Euler(270, 0, 0));
        enemiesLeft++;
        //Debug.Log("Enemy2");
    }

    Vector3 RandomNavMeshPoint(Vector3 center, float radius)
    {
        for (int i = 0; i < 20; i++)
        {
            Vector3 random = center + Random.insideUnitSphere * radius;

            if (NavMesh.SamplePosition(random, out NavMeshHit hit, 1.5f, NavMesh.AllAreas))
            {
                return hit.position;
            }
        }
        return center;
    }

    void RoomComplete()
    {
        //Debug.Log("room cleared");
        door.RoomEffectsEnabled();
        door.hasClearedRoom = true;
    }
}
