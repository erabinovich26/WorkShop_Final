using System.Collections;
using UnityEngine;
using UnityEngine.AI;


[RequireComponent(typeof(NavMeshAgent))]
public class EnemyExplode : MonoBehaviour
{
    public GameObject explosion;
    Rigidbody rb;
    EnemyHealth healthScript;
    NavMeshAgent navMeshAgent;
    public Transform player;
    public float distance;

    [Header("Movement variables-----------------------")]

    public float spawnMoveDelay = 1.5f;
    public float walkSpeed = 4;

    [Header("Dash variables---------------------------")]

    public float dashDistance = 2;
    public float dashDuration = .4f;
    public float dashCooldown = 3.5f;
    private float lastDashTime = 3f;
    public float followRadius;
    public bool isexploding = false;
    private float timeAlive;



    void Start()
    {
        healthScript = GetComponent<EnemyHealth>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody>();
        navMeshAgent = GetComponent<NavMeshAgent>();
        spawnMoveDelay = 1.5f; //this overrides whatever is in the editor
        followRadius = 15f;
    }

    void Update()
    {
        timeAlive += Time.deltaTime; 

        if (timeAlive >= 15)
        {
            followRadius = 25f;
        }

        if (isexploding == true)
        {
            return;
        }

        float distance = Vector3.Distance(player.position, transform.position);
        bool canDash = timeAlive >= lastDashTime + dashCooldown;
        //Debug.Log(distance);

        if (distance <= 2 && timeAlive >= spawnMoveDelay) // dash
        {
            StartCoroutine(Explode());
        }

        else if (distance <= followRadius && timeAlive >= spawnMoveDelay) // walk toawrds player
        {
            transform.LookAt(player.transform);
            navMeshAgent.isStopped = false; 
            navMeshAgent.destination = player.position;
        }

        else // sit still
        {
            navMeshAgent.isStopped = true; 
        }
    }

    IEnumerator Explode()
    {
        isexploding = true;

        transform.LookAt(player.transform);
        navMeshAgent.enabled = false; 
        rb.isKinematic = false;

        yield return new WaitForSeconds(.1f);

        Instantiate(explosion, transform.position, Quaternion.identity);

        yield return new WaitForSeconds(.1f);

        /*
        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;
        navMeshAgent.enabled = true;
        navMeshAgent.Warp(transform.position);
        isexploding = false;
        */
        healthScript.Die();
    }
}
