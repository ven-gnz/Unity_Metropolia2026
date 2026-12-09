using UnityEngine;
using UnityEngine.AI;

public class BossAI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private NavMeshAgent _agent;

    private float attackEnterRange = 3f;
    private float attackExitRange = 5f;
    private float repathRate = 0.15f;
    private float nextRepathTime;

    PlayerController playerController;
    private bool canAttack;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _agent.updateRotation = false;
        playerController = FindAnyObjectByType<PlayerController>();

    }

    public void StopForAttack()
    {
        _agent.isStopped = true;
    }

    public void ResumeChasing(Transform player)
    {
        _agent.isStopped = false;
        _agent.SetDestination(player.position);
    }

    void Start()
    {

    }
  


 

    // Update is called once per frame
    void Update()
    {
        if (!_agent.isActiveAndEnabled || !_agent.isOnNavMesh)
            return;

        Vector2 playerPos = new Vector2(playerController.transform.position.x, playerController.transform.position.y);
        float distance = Vector2.Distance(
            new Vector2(transform.position.x, transform.position.y)
            , playerPos);

        if (!canAttack && distance <= attackEnterRange)
        {
            canAttack = true;
            StopForAttack();
        }
        else if (canAttack && distance >= attackExitRange)
        {
            canAttack = false;
        }

        if (!canAttack && Time.time >= nextRepathTime)
        {
            _agent.SetDestination(playerController.transform.position);
            nextRepathTime = Time.time + repathRate;
        }

        if (canAttack)
        {
            ChooseAttack();
        }

    }

    private void ChooseAttack()
    {
        Debug.Log("Attack!");
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawSphere(Vector3.zero, attackExitRange);

        Gizmos.color = Color.red;
        Gizmos.DrawSphere(Vector3.zero, attackEnterRange);
    }
}
