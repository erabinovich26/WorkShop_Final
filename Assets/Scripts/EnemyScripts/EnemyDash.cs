using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.AI;


[RequireComponent(typeof(NavMeshAgent))]
public class EnemyDash : MonoBehaviour
{
    Rigidbody rb;
    NavMeshAgent navMeshAgent;
    public Transform Player;
    public float distance;

    [Header("Movement variables-----------------------")]

    public float walkSpeed = 4;

    [Header("Dash variables---------------------------")]

    public float dashDistance = 2;
    public float dashDuration = .3f;
    public float dashCooldown = 2f;
    private float lastDashTime = -100f;
    private Vector3 dashDirection;
    public bool isDashing = false;

    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (isDashing)
        {
            return;
        }

        float distance = Vector3.Distance(Player.position, transform.position);
        bool canDash = Time.time >= lastDashTime + dashCooldown;
        //Debug.Log(distance);

        if (distance <= 4 && canDash) // dash
        {
            StartCoroutine(Dash());
        }

        else if (distance <= 10f) // walk toawrds player
        {
            transform.LookAt(Player.transform);
            navMeshAgent.isStopped = false; 
            navMeshAgent.destination = Player.position;
        }

        else // sit still
        {
            navMeshAgent.isStopped = true; 
        }
    }

    IEnumerator Dash()
    {
        isDashing = true;
        lastDashTime = Time.time;

        transform.LookAt(Player.transform);
        float dashSpeed = dashDistance / dashDuration;
        navMeshAgent.enabled = false; 
        rb.isKinematic = false;

        rb.AddForce((transform.forward * dashSpeed), ForceMode.VelocityChange);

        yield return new WaitForSeconds(dashDuration);

        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;
        navMeshAgent.enabled = true;
        navMeshAgent.Warp(transform.position); 
        isDashing = false;
    }
}
