using NUnit.Framework;
using System.Collections.Generic;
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

    enum Attack { ClawLeft, ClawRight, Stomp}
    private int maxQueuedAttacks = 5;
    private Queue<Attack> attackQueue = new Queue<Attack>();

    PlayerController playerController;
    private bool canAttack;
    private bool isAttacking;

    [SerializeField] Animator _animator;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _agent.updateRotation = false;
        playerController = FindAnyObjectByType<PlayerController>();
        _animator = GetComponentInChildren<Animator>();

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

        BufferAttacks();

        if (!canAttack && distance <= attackEnterRange)
        {
            canAttack = true;
            StopForAttack();
        }
        else if (canAttack && distance >= attackExitRange)
        {
            canAttack = false;
            ResumeChasing(playerController.transform);
        }

        if (!canAttack && Time.time >= nextRepathTime)
        {
            _agent.SetDestination(playerController.transform.position);
            nextRepathTime = Time.time + repathRate;
        }

        if (canAttack && !isAttacking)
        {
            ExecuteAttack();
        }

    }

    private void ExecuteAttack()
    {
        if (attackQueue.Count == 0)
            BufferAttacks();

        Attack nextAttack = attackQueue.Dequeue();

        switch (nextAttack)
        {
            case Attack.ClawLeft:
                _animator.SetTrigger("ClawLeft");
                break;

            case Attack.ClawRight:
                _animator.SetTrigger("ClawRight");
                break;

            case Attack.Stomp:
                Debug.Log("Stomp!");
                break;
        }

    }

    private Attack ChooseAttack()
    {
        float choice = UnityEngine.Random.value;

        if (choice > 0.8f)
        {
            return Attack.Stomp;
        }

        return UnityEngine.Random.value > 0.64f
            ? Attack.ClawLeft
            : Attack.ClawRight;
    }

    private void BufferAttacks()
    {
        while(attackQueue.Count < maxQueuedAttacks)
        {
            attackQueue.Enqueue(ChooseAttack());
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawSphere(Vector3.zero, attackExitRange);

        Gizmos.color = Color.red;
        Gizmos.DrawSphere(Vector3.zero, attackEnterRange);
    }

    public void AttackFinished()
    {
        isAttacking = false;
    }
}
