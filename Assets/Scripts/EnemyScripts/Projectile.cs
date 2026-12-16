using UnityEngine;
using UnityEngine.Rendering;

public class Projectile : MonoBehaviour
{
    private Vector3 direction;
    public GameObject projectileParticles;
    public float speed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public void Fire(Vector3 shotDirection)
    {
        direction = shotDirection;
        transform.forward = direction;
    }

    void Update()
    {
        float step = speed * Time.deltaTime;
        transform.position += direction * step;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            return;
        }
        else if (other.CompareTag("Enemy"))
        {
            return;
        }
        else if (other.CompareTag("Projectile"))
        {
            return;
        }
        else if (other.CompareTag("Pot"))
        {
            BreakPot(other);
        }
        else
        {
            Instantiate(projectileParticles, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }

    void BreakPot(Collider pot)
    {
        MeshRenderer meshRenderer = pot.GetComponent<MeshRenderer>();
        BoxCollider collider = pot.GetComponent<BoxCollider>();

        if (meshRenderer != null)
        {
            meshRenderer.enabled = false;
            collider.enabled = false;
        }

        Transform breakAnim = pot.transform.Find("breakAnim");

        if (breakAnim != null)
        {
            breakAnim.gameObject.SetActive(true);
        }
    }
}
