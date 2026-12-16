using System.Collections;
using UnityEngine;
using UnityEngine.AI;


[RequireComponent(typeof(NavMeshAgent))]
public class EnemyShoot : MonoBehaviour
{
    public GameObject projectilePrefab;
    Rigidbody rb;
    NavMeshAgent navMeshAgent;
    public Transform player;
    public float distance;

    [Header("Movement variables-----------------------")]

    public float spawnMoveDelay = 1.5f;
    public float walkSpeed = 4;

    [Header("Shoot variables---------------------------")]

    public float shootDuration = 2f;
    public float shootCooldown = 3.5f;
    private float lastShootTime = 0;
    public float followRadius;
    public bool isShooting = false;
    private float timeAlive;

    [Header("Flee variables---------------------------")]

    private float nextRepathTime;
    public float repathInterval = .25f;
    public float fleeDistance = 8;



    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody>();
        navMeshAgent = GetComponent<NavMeshAgent>();
        spawnMoveDelay = 1.5f; //this overrides whatever is in the editor
        followRadius = 15f;
    }

    void Update()
    {
        timeAlive += Time.deltaTime; 

        /*
        if (timeAlive >= 15)
        {
            followRadius = 25f;
        }
        */

        if (isShooting)
        {
            return;
        }

        float distance = Vector3.Distance(player.position, transform.position);
        bool canShoot = timeAlive >= lastShootTime + shootCooldown;
        //Debug.Log(distance);

        if (distance < 9 && timeAlive >= spawnMoveDelay) // move away from the player
        {
            if (Time.time < nextRepathTime) return;
            nextRepathTime = Time.time + repathInterval;

            Vector3 awayDir = (transform.position - player.position).normalized;
            Vector3 target = transform.position + awayDir * fleeDistance;

            if(NavMesh.SamplePosition(target, out NavMeshHit hit, fleeDistance, NavMesh.AllAreas))
            {
                navMeshAgent.SetDestination(hit.position);
            }
        }
        else if (distance >= 9 && distance <= 12 && timeAlive >= spawnMoveDelay) // shoots if between 9 and 10
        {
            navMeshAgent.ResetPath();
            FacePlayer();

            if(canShoot)
            {
                StartCoroutine(Shoot());
            }
        }
        else if (distance > 12 && timeAlive >= spawnMoveDelay) // move towards player 
        {
            transform.LookAt(player.transform);
            navMeshAgent.isStopped = false;
            // navMeshAgent.destination = player.position;
            navMeshAgent.SetDestination(player.position);
        }
        else
        {
            return;
        }
    }

    void FacePlayer()
    {
        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        if(dir.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(dir);
        }
    }

    IEnumerator Shoot()
    {
        //Debug.Log("shooting");

        isShooting = true;
        lastShootTime = timeAlive;

        transform.LookAt(player.transform);
        navMeshAgent.enabled = false;
        rb.isKinematic = false;

        yield return new WaitForSeconds(.1f);

        Vector3 spawnPos = transform.position + transform.forward * .8f;
        GameObject projectile = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
        projectile.GetComponent<Projectile>().Fire(transform.forward);

        yield return new WaitForSeconds(.65f);

        spawnPos = transform.position + transform.forward * .8f;
        projectile = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
        projectile.GetComponent<Projectile>().Fire(transform.forward);

        yield return new WaitForSeconds(.65f);

        spawnPos = transform.position + transform.forward * .8f;
        projectile = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
        projectile.GetComponent<Projectile>().Fire(transform.forward);

        yield return new WaitForSeconds(.65f);

        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;
        navMeshAgent.enabled = true;
        navMeshAgent.Warp(transform.position);
        isShooting = false;

        yield return new WaitForSeconds(.65f);

        //Debug.Log("done shooting");
    }

}
