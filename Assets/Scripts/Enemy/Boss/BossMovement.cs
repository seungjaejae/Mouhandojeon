using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class BossMovement : MonoBehaviour
{
    private Collider2D col;
    private Rigidbody2D rb;
    private Animator animator;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float flyingSpeed;
    private Transform startLocation;
    private Coroutine patternCoroutine;

    private void Awake()
    {
        col = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        startLocation = StageManager.Instance.bossStart;
    }
    private void Start()
    {
        patternCoroutine = StartCoroutine(PatternCoroutine());

    }

    private void OnEnable()
    {
        EventHub.Instance.RegisterEvent<InGameStructs.BossGotHitEvent>(OnBossGotHit);

        EventHub.Instance.RegisterEvent<InGameStructs.BossDiedEvent>(OnBossDied);
    }

    private void OnDisable()
    {
        EventHub.Instance.UnregisterEvent<InGameStructs.BossGotHitEvent>(OnBossGotHit);

        EventHub.Instance.UnregisterEvent<InGameStructs.BossDiedEvent>(OnBossDied);
    }

    private void Update()
    {
        animator.SetFloat("Height", transform.position.y);
    }

    private void OnBossGotHit(InGameStructs.BossGotHitEvent evt)
    {
        if(patternCoroutine != null)
        {
            StopCoroutine(patternCoroutine);
            StopAllCoroutines();
        }
        

        rb.velocity = Vector2.zero;
        rb.gravityScale = 1;
        animator.ResetTrigger("Move");
        animator.ResetTrigger("Attack");
        animator.ResetTrigger("Fire");
        animator.ResetTrigger("Jump");

        animator.SetTrigger("Hit");

        StartCoroutine(BackCoroutine());

    }

    private void OnBossDied(InGameStructs.BossDiedEvent evt)
    {
        animator.SetTrigger("Died");
    }

    private IEnumerator PatternCoroutine()
    {
        yield return new WaitForSeconds(5f);

        while (true)
        {
            animator.SetTrigger("Move");
            float timer = 0f;
            while (timer < 3f)
            {
                rb.velocity = new Vector2(-moveSpeed, rb.velocity.y);
                timer += Time.deltaTime;
                yield return null;
            }
            rb.velocity = Vector2.zero;

            yield return StartCoroutine(AttackCoroutine());
            yield return new WaitForSeconds(4f);

            transform.localScale = new Vector3(-1, 1, 1);
            timer = 0f;
            animator.SetTrigger("Move");
            while (timer < 3f)
            {
                rb.velocity = new Vector2(moveSpeed, rb.velocity.y);
                timer += Time.deltaTime;
                yield return null;
            }

            rb.velocity = Vector2.zero;
            yield return new WaitForSeconds(2f);

            transform.localScale = new Vector3(1, 1, 1);

            yield return StartCoroutine(FlyCoroutine(Vector3.left));

            transform.localScale = new Vector3(-1, 1, 1);

            yield return new WaitForSeconds(3f);

            yield return StartCoroutine(SkillCoroutine());

            yield return StartCoroutine(FlyCoroutine(Vector3.right));

            transform.localScale = new Vector3(1, 1, 1);

            rb.velocity = Vector2.zero;
            yield return new WaitForSeconds(6f);
        }
    }

    private IEnumerator FlyCoroutine(Vector3 dir)
    {
        rb.velocity = Vector2.zero;
        animator.SetTrigger("Jump");
        animator.ResetTrigger("Attack");
        animator.ResetTrigger("Fire");
        yield return new WaitForSeconds(1f);

        rb.gravityScale = 0;

        float timer = 0f;
        while (timer < 1f)
        {
            rb.velocity = Vector2.up * moveSpeed;
            timer += Time.deltaTime;
            yield return null;
        }
        rb.velocity = Vector2.zero;
        timer = 0f;
        while (timer < 3f)
        {
            transform.position += dir * flyingSpeed * Time.deltaTime;
            timer += Time.deltaTime;
            yield return null;
        }
        rb.velocity = Vector2.zero;
        rb.gravityScale = 1;
        timer = 0f;

        yield return null;
    }

    private IEnumerator AttackCoroutine()
    {
        animator.ResetTrigger("Jump");
        animator.ResetTrigger("Fire");
        animator.SetTrigger("Attack");
        yield return new WaitForSeconds(1f);
        animator.SetTrigger("Attack");
        yield return new WaitForSeconds(1f);
        animator.SetTrigger("Attack");
        yield return new WaitForSeconds(1f);
    }

    private IEnumerator SkillCoroutine()
    {
        animator.SetTrigger("Fire");
        yield return new WaitForSeconds(3f);
    }

    private IEnumerator BackCoroutine()
    {
        rb.gravityScale = 0;
        yield return new WaitForSeconds(1f);
        float timer = 0f;
        animator.SetTrigger("Jump");
        yield return new WaitForSeconds(0.5f);
        while (timer < 1f)
        {
            rb.velocity = Vector2.up * moveSpeed;
            timer += Time.deltaTime;
            yield return null;
        }
        rb.velocity = Vector2.zero;

        while (transform.position.x < startLocation.position.x)
        {
            transform.position += Vector3.right * flyingSpeed * Time.deltaTime;
            yield return null;
        }
        rb.velocity = Vector2.zero;
        rb.gravityScale = 1f;
        transform.localScale = new Vector3(1, 1, 1);
        yield return new WaitForSeconds(10f);

        patternCoroutine = StartCoroutine(PatternCoroutine());
    }
}
