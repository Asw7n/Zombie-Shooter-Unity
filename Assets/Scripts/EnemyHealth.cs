using TMPro;
using UnityEngine;
using UnityEngine.AI;


public class EnemyHealth : MonoBehaviour
{
    [SerializeField] float hitPoints = 100f;
    public bool isDead = false;
    public bool isDamageHappen;

    NavMeshAgent agent;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }
    public void TakeDamage(float damage)
    {
        isDamageHappen = true;
        hitPoints -= damage;

        if (hitPoints <= 0)
        {
            agent.enabled = false;
            GetComponent<Animator>().SetTrigger("Die");
            Destroy(gameObject, 5f);

        }

    }
}