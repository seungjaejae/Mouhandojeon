using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyMovements : MonoBehaviour
{
    public EnemyData enemyData;
    private float moveSpeed;
    private float moveRange;
    private float moveDuration;
    private float sightRange;
    private float attackRange;
    private float waitTime;
    private float attackCooldown;


    private Transform player;
    private Rigidbody2D rb;
    private Coroutine moveCoroutine;
    private Animator animator;
    private float distanceToPlayer;
    private float attackTimer = 0f;

    public EnemyState currentState;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }
    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;

        InitializeData();

        SetState(EnemyState.Patrol);

        StartCoroutine(AiThinkRoutine());
    }

    public void PlayHit()
    {
        animator.SetTrigger("isHit");
    }

    public void PlayDie()
    {
        if (currentState == EnemyState.Die) return;

        Debug.Log("Enemy has died.");

        currentState = EnemyState.Die;

        animator.ResetTrigger("isHit");
        animator.ResetTrigger("Attack");

        animator.SetTrigger("isDied");

        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;

        rb.constraints = RigidbodyConstraints2D.FreezeAll;

        var movements = GetComponent<EnemyMovements>();
        if (movements != null)
            movements.enabled = false;

    }

    private void InitializeData()
    {
        moveSpeed = enemyData.moveSpeed;
        moveRange = enemyData.moveRange;
        moveDuration = enemyData.moveDuration;
        sightRange = enemyData.sightRange;
        attackRange = enemyData.attackRange;
        waitTime = enemyData.waitTime;
        attackCooldown = enemyData.attackCooldown;

        attackTimer = 0f;
        distanceToPlayer = Mathf.Infinity;

        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (animator == null) animator = GetComponent<Animator>();

        Debug.Log($"{gameObject.name}의 데이터 초기화 완료.");
    }

    private void SetState(EnemyState newState)
    {
        if (currentState == newState) return;

        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
        }

        currentState = newState;

        switch (currentState)
        {
            case EnemyState.Patrol:
                moveCoroutine = StartCoroutine(PatrolRoutine());
                break;
            case EnemyState.Chase:
                moveCoroutine = null;
                break;
        }
    }

    private IEnumerator AiThinkRoutine()
    {
        while (currentState != EnemyState.Die)
        {
            if (player != null)
            {
                distanceToPlayer = Vector2.Distance(transform.position, player.position);

                if (distanceToPlayer < sightRange)
                {
                    if (moveCoroutine != null)
                    {
                        StopCoroutine(moveCoroutine); moveCoroutine = null;
                    }
                    HandleChaseAndAttack();
                }
                else
                {
                    if (moveCoroutine == null)
                    {
                        moveCoroutine = StartCoroutine(PatrolRoutine());
                    }
                }

                animator.SetFloat("moveV", Mathf.Abs(rb.velocity.x));

                yield return new WaitForSeconds(0.2f);
            }
        }
    }

    private void HandleChaseAndAttack()
    {
        Vector2 direction = (player.position - transform.position).normalized;

        transform.rotation = direction.x > 0 ? Quaternion.Euler(0, 0, 0) : Quaternion.Euler(0, 180, 0);

        if (distanceToPlayer <= attackRange)
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
            if (attackTimer <= 0f) StartCoroutine(ExecuteAttack());
        }
        else
        {
            currentState = EnemyState.Chase;

            rb.velocity = new Vector2(direction.x * moveSpeed, rb.velocity.y);
        }
    }
    private IEnumerator ExecuteAttack()
    {
        attackTimer = attackCooldown;
        animator.SetTrigger("Attack");

        yield return new WaitForSeconds(0.5f);

        attackTimer = 0f;
    }

    private IEnumerator PatrolRoutine()
    {
        currentState = EnemyState.Patrol;
        while (true)
        {
            float targetRotation = transform.rotation.eulerAngles.y == 0 ? 0 : 180;
            float dirX = targetRotation == 0 ? 1 : -1;

            float timer = 0f;
            while (timer < moveDuration)
            {
                rb.velocity = new Vector2(dirX * moveSpeed, rb.velocity.y);
                timer += Time.deltaTime;
                yield return null;
            }

            rb.velocity = Vector2.zero;
            yield return new WaitForSeconds(waitTime);

            transform.rotation = (transform.rotation.eulerAngles.y == 0) ? Quaternion.Euler(0, 180, 0) : Quaternion.Euler(0, 0, 0);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("InvisibleWall"))
        {
            StopCoroutine(moveCoroutine);
            transform.rotation = (transform.rotation.eulerAngles.y == 0) ? Quaternion.Euler(0, 180, 0) : Quaternion.Euler(0, 0, 0);
            moveCoroutine = StartCoroutine(PatrolRoutine());
        }
    }
}
