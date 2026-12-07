using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float chaseRange = 5f;
    [SerializeField] float turnSpeed = 5f;
    [SerializeField] EnemyHealth enemyhHealth;
    NavMeshAgent navMeshAgent;

    bool isProvoked;

    float distanceTotarget = Mathf.Infinity;

    Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {


        distanceTotarget = Vector3.Distance(transform.position, target.position);

        if (isProvoked || enemyhHealth.isDamageHappen)
        {
            EngageTarget();
        }
        else if (distanceTotarget <= chaseRange)
        {
            isProvoked = true;
        }

    }

    private void EngageTarget()
    {
        FaceTarget();

        if (distanceTotarget >= navMeshAgent.stoppingDistance)
        {
            ChaseTarget();
        }
        if (distanceTotarget <= navMeshAgent.stoppingDistance)
        {
            AttackTarget();
        }
    }



    private void ChaseTarget()
    {
        GetComponent<Animator>().SetBool("Attack", false);
        navMeshAgent.SetDestination(target.position);
        GetComponent<Animator>().SetTrigger("Move");
    }

    private void AttackTarget()
    {
        GetComponent<Animator>().SetBool("Attack", true);
        //Debug.Log(name + "has found you" + target.name);
    }

    void FaceTarget()
    {
        Vector3 diraction = (target.position - transform.position).normalized;
        Quaternion looRotation = Quaternion.LookRotation(new Vector3(diraction.x, 0, diraction.z));
        transform.rotation = Quaternion.Slerp(transform.rotation, looRotation, Time.deltaTime * turnSpeed);
    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
    }
}


