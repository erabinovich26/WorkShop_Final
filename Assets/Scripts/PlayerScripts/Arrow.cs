using UnityEngine;

public class Arrow : MonoBehaviour
{
    public float speed = 25f;
    public float radius = .2f;
    public float damage;
    public float damageMultiplier = PlayerStatsHolder.damageMulti;

    Vector3 direction;
    float remainingDistance;
    
   

    public void Launch(Vector3 shotDirection, float distance)
    {
        direction = shotDirection;
        remainingDistance = distance;
        transform.forward = direction;
        damage = (PlayerStatsHolder.baseDamage + (distance / 2)) * PlayerStatsHolder.damageMulti;
    }

    void Update()
    {
        float step = Mathf.Min(speed * Time.deltaTime, remainingDistance);

        if (Physics.SphereCast(transform.position, radius, direction, out RaycastHit hit, step, ~0, QueryTriggerInteraction.Collide))   //hit logic. the sphere cast is checking to see if it collided with anything, and if it did the if statement is true, and it returns (hit). if it isnt true which is most of the time it moves onto the rest of the code.
        {
            if (hit.collider.CompareTag("Pot"))
            {
                BreakPot(hit.collider);
            }
            else if (hit.collider.CompareTag("Enemy"))
            {
                EnemyHealth enemy = hit.collider.GetComponentInParent<EnemyHealth>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                    //Debug.Log("multiplier is " + PlayerStatsHolder.damageMulti);
                    //Debug.Log("base damage is " + PlayerStatsHolder.baseDamage);
                    Destroy(gameObject);
                }
            }

                transform.position += direction * hit.distance;
            End(hit.collider);
            return;
        }

        transform.position += direction * step; 
        remainingDistance -= step;

        if (remainingDistance <= 0)   //this will trigger if the arrow doesnt end up hitting anything, but instead just reaches its max distance. 
        {
            End(hit.collider);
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

    void End(Collider hit)
    {
        if(hit != null)
        {
            if (hit.CompareTag("Pot"))
            {
                return;
            }
            else
            {
                Destroy(gameObject);
            }
        }
        else 
        {
            Destroy(gameObject);
        }
        
    }

    
}
