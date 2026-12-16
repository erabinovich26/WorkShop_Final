using UnityEngine;
using System.Collections;
using UnityEngine.AI;

public class ParticleKill : MonoBehaviour
{
    public float aliveTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Wait());
    }

    IEnumerator Wait()
    {

        yield return new WaitForSeconds(aliveTime);

        Destroy(gameObject);
    }
}
