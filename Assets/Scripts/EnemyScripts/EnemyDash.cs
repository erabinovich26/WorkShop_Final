using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.AI;


[RequireComponent(typeof(NavMeshAgent))]
public class EnemyDash : MonoBehaviour
{
    enum EnemyState
    {
        Move,
        Follow,
        Dash,
    }

    Rigidbody rb;
    NavMeshAgent navMeshAgent;
    public Transform Player;
    public float distance;

    [Header("Movement variables-----------------------")]

    public float walkSpeed = 4;

    [Header("Dash variables---------------------------")]

    public float dashDistance = 6;
    public float dashDuration = .20f;
    private float dashTimer;
    private Vector3 dashDirection;

    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        float distance = Vector3.Distance(Player.position, transform.position);
        //Debug.Log(distance);

        if (distance <= 4) // dash
        {
            transform.LookAt(Player.transform);
            Debug.Log("dash");
            float dashSpeed = dashDistance / dashDuration;
            
            rb.AddForce((transform.forward * dashSpeed).normalized, ForceMode.Impulse);

            //dashTimer += Time.deltaTime;
        }

        else if (distance <= 10f) // walk toawrds player
        {
            transform.LookAt(Player.transform);
            Debug.Log("walk");
            navMeshAgent.isStopped = false; 
            navMeshAgent.destination = Player.position;
        }

        else // sit still
        {
            Debug.Log("sit still");
            navMeshAgent.isStopped = true; 
        }
    }
}
