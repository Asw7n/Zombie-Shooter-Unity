
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{

    [SerializeField] float damage = 20f;
    [SerializeField] float attackrange = 3f; 

    PlayerHealth target;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        target = FindFirstObjectByType<PlayerHealth>();
    }

    public void AttackHitEvent()

    {
        if (target == null) return;
        float distanceToPlayer = Vector3.Distance(transform.position, target.transform.position);

        if (distanceToPlayer <= attackrange)
        {
            target.TakeDamage(damage);
        }
        //Debug.Log("Enemy Attacked");
    }


}


