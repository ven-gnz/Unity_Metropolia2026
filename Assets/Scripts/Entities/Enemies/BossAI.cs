using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class BossAI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private NavMeshAgent _agent;

    private float attackEnterRange = 3.75f;
    private float attackExitRange = 5f;
    private float repathRate = 0.15f;
    private float nextRepathTime;

    enum Attack { ClawLeft, ClawRight, StompLeft, StompRight}
    private Attack currentAttack;
    private int maxQueuedAttacks = 25;
    private Attack lastPreferredAttack;
    private bool hasPreferredAttack;
    private Queue<Attack> attackQueue = new Queue<Attack>();


    private float hitboxOffset = 0.1f;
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

        Vector2 playerPos = new Vector2(
            playerController.transform.position.x,
            playerController.transform.position.y);
        float distance = Vector2.Distance(
            new Vector2(transform.position.x, transform.position.y)
            , playerPos);

        if (distance >= attackExitRange)
        {
            if (canAttack)
            {
                canAttack = false;
                attackQueue.Clear();
                hasPreferredAttack = false;
                ResumeChasing(playerController.transform);
            }
        }

        else if (!canAttack && distance <= attackEnterRange)
        {
            canAttack = true;
            StopForAttack();
            attackQueue.Clear();
            hasPreferredAttack = false;
        }

        if (!canAttack && Time.time >= nextRepathTime)
        {
            _agent.SetDestination(playerController.transform.position);
            nextRepathTime = Time.time + repathRate;
        }

        if (canAttack)
        {
            Attack preferred = GetPreferredAttackFromPlayerQuadrant();

            if (attackQueue.Count == 0 ||
                !hasPreferredAttack ||
                preferred != lastPreferredAttack)
            {
                attackQueue.Clear();
                BufferAttacks();
            }
        }

        if (canAttack && !isAttacking && attackQueue.Count > 0)
        {
            ExecuteAttack();
        }

    }

    private void ExecuteAttack()
    {
        if (attackQueue.Count == 0)
            BufferAttacks();

        Attack nextAttack = attackQueue.Dequeue();
        currentAttack = nextAttack;
        isAttacking = true;
        switch (nextAttack)
        {
            case Attack.ClawLeft:
                _animator.SetTrigger("ClawLeft");
                break;

            case Attack.ClawRight:
                _animator.SetTrigger("ClawRight");
                break;

            case Attack.StompLeft:
                _animator.SetTrigger("StompLeft");
                break;
            case Attack.StompRight:
                _animator.SetTrigger("StompRight");
                break;
        }
        CheckAttackHit();

    }

    private Attack GetPreferredAttackFromPlayerQuadrant()
    {
        Vector2 offset = (Vector2)playerController.transform.position -
                         (Vector2)transform.position;

        if (offset.x < 0 && offset.y >= 0)
            return Attack.ClawLeft;

        if (offset.x >= 0 && offset.y >= 0)
            return Attack.ClawRight;

        if (offset.x < 0 && offset.y < 0)
            return Attack.StompLeft;

        return Attack.StompRight;
    }



    private void BufferAttacks()
    {
   

        Attack preferred = GetPreferredAttackFromPlayerQuadrant();

        while (attackQueue.Count < maxQueuedAttacks)
        {
            if (Random.value < 0.7f)
            {
                attackQueue.Enqueue(preferred);
            }
            else
            {
                Attack randomAttack = (Attack)Random.Range(0, 4);
                attackQueue.Enqueue(randomAttack);
            }
        }

        lastPreferredAttack = preferred;
        hasPreferredAttack = true;
    }

    float triangleRadius = 5.25f;
    private void OnDrawGizmos()
    {
        Vector3 origin = transform.position;
        origin.z += hitboxOffset;

        Gizmos.color = Color.orange;
        Gizmos.DrawWireSphere(origin, attackEnterRange);

        Gizmos.color = Color.orangeRed;
        Gizmos.DrawWireSphere(origin, attackExitRange);

        // Four quadrants
        DrawQuadrantTriangle(origin, 1, 1, Color.red);     // Top right
        DrawQuadrantTriangle(origin, -1, 1, Color.blue);   // Top left
        DrawQuadrantTriangle(origin, -1, -1, Color.yellow);// Bottom left
        DrawQuadrantTriangle(origin, 1, -1, Color.green);  // Bottom right
    }

    private void DrawQuadrantTriangle(
        Vector3 origin,
        int xDirection,
        int yDirection,
        Color color)
    {
        Vector3 pointA = origin;

        Vector3 pointB = origin + new Vector3(
            xDirection * triangleRadius, 0f, 0f);

        Vector3 pointC = origin + new Vector3(
            0f, yDirection * triangleRadius, 0f);

        Gizmos.color = color;

        Gizmos.DrawLine(pointA, pointB);
        Gizmos.DrawLine(pointA, pointC);
        Gizmos.DrawLine(pointB, pointC);
    }

    private bool IsPlayerInsideQuadrant(Attack attack)
    {

        Vector2 offset = (Vector2)playerController.transform.position -
                         (Vector2)transform.position;

        if (offset.sqrMagnitude > triangleRadius * triangleRadius)
            return false;

        switch (attack)
        {
            case Attack.ClawLeft:
                return offset.x < 0 && offset.y > 0;

            case Attack.ClawRight:
                return offset.x > 0 && offset.y > 0;

            case Attack.StompLeft:
                return offset.x < 0 && offset.y < 0;

            case Attack.StompRight:
                return offset.x > 0 && offset.y < 0;
        }

        return false;
    }

    public void CheckAttackHit()
    {
        if (IsPlayerInsideQuadrant(currentAttack))
        {
            Debug.Log(currentAttack + " HIT PLAYER!");
        }
        else
        {
            Debug.Log(currentAttack + " MISSED PLAYER!");
        }
    }

    public void AttackFinished()
    {
        isAttacking = false;
    }


}
