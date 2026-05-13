using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public PlayerStats playerStats;
    
    private float attackCooldown;
    private float speed;

    private Rigidbody2D rb;
    private Collider2D col;
    private Animator animator;
    
    private int comboStep = 0;
    private float comboMaxTime = 2f;

    private bool isOnLand = true;

    private PlayerState currentState = PlayerState.Idle;


    void Start()
    {
        Initialize();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();

        EventHub.Instance.RegisterEvent<InGameStructs.MoveInputEvent>(OnMoveInput);
        EventHub.Instance.RegisterEvent<InGameStructs.JumpInputEvent>(OnJumpInput);
        EventHub.Instance.RegisterEvent<InGameStructs.AttackInputEvent>(OnAttackInput);
        EventHub.Instance.RegisterEvent<InGameStructs.PlayerHitEvent>(OnPlayerHit);
        EventHub.Instance.RegisterEvent<InGameStructs.PlayerLandedEvent>(OnPlayerLanded);
        EventHub.Instance.RegisterEvent<InGameStructs.PlayerDiedEvent>(OnPlayerDied);
    }

    private void OnDisable()
    {
        EventHub.Instance.UnregisterEvent<InGameStructs.MoveInputEvent>(OnMoveInput);
        EventHub.Instance.UnregisterEvent<InGameStructs.JumpInputEvent>(OnJumpInput);
        EventHub.Instance.UnregisterEvent<InGameStructs.AttackInputEvent>(OnAttackInput);
        EventHub.Instance.UnregisterEvent<InGameStructs.PlayerHitEvent>(OnPlayerHit);
        EventHub.Instance.UnregisterEvent<InGameStructs.PlayerLandedEvent>(OnPlayerLanded);
        EventHub.Instance.UnregisterEvent<InGameStructs.PlayerDiedEvent>(OnPlayerDied);
    }

    private void Initialize()
    {
        attackCooldown = GameManager.Instance.currentSavedData.attackCooldown;
        speed = GameManager.Instance.currentSavedData.speed;
    }

    private void OnMoveInput(InGameStructs.MoveInputEvent evt)
    {
        float h = evt.horizontal;

        if(h < 0)
        {
            currentState = PlayerState.Running;
            transform.rotation = Quaternion.Euler(0, 180, 0);
            rb.velocity = new Vector2(- speed, rb.velocity.y);
            animator.SetFloat("Speed", speed);
        }
        else if(h > 0)
        {
            currentState = PlayerState.Running;
            transform.rotation = Quaternion.Euler(0, 0, 0);
            rb.velocity = new Vector2(speed, rb.velocity.y);
            animator.SetFloat("Speed", speed);
        }
        else
        {
            currentState = PlayerState.Idle;
            rb.velocity = new Vector2(0, rb.velocity.y);
            animator.SetFloat("Speed", 0f);
        }
    }

    private void OnJumpInput(InGameStructs.JumpInputEvent evt)
    {
        if(!isOnLand) return;
        if(currentState != PlayerState.Jumping && currentState != PlayerState.Falling)
        {
            StartCoroutine(JumpCoroutine());
        }
    }

    private void OnAttackInput(InGameStructs.AttackInputEvent evt)
    {
        if (currentState == PlayerState.Idle || currentState == PlayerState.Running)
        {
            if(comboStep == 0)
            {
                StartCoroutine(Attack1Routine());
            }
            else if (comboStep == 1)
            {
                StartCoroutine(Attack2Routine());
            }
        }
        
    }

    private void OnPlayerHit(InGameStructs.PlayerHitEvent evt)
    {
        if(currentState == PlayerState.Hit || currentState == PlayerState.Dead) return;

        currentState = PlayerState.Hit;
        StartCoroutine(HitCoroutine());

        rb.velocity = Vector2.zero;
        rb.AddForce(evt.hitDirection * 5f, ForceMode2D.Impulse);
    }
    
    private void OnPlayerLanded(InGameStructs.PlayerLandedEvent evt)
    {
        if(currentState == PlayerState.Falling)
        {
            currentState = PlayerState.Idle;

            animator.ResetTrigger("Jump");
            animator.SetTrigger("Land");

            rb.velocity = new Vector2(0, 0);
        }
    }

    private void OnPlayerDied(InGameStructs.PlayerDiedEvent evt)
    {
        rb.gravityScale = 0;
        rb.velocity = Vector2.zero;
        col.enabled = false;
        
        currentState = PlayerState.Dead;

        Debug.Log("Player has died.");
        StopAllCoroutines();

        animator.ResetTrigger("Hit");
        animator.ResetTrigger("Attack1");
        animator.ResetTrigger("Attack2");
        animator.ResetTrigger("Jump");
        animator.ResetTrigger("Land");

        animator.SetTrigger("isDied");
    }

    private Coroutine comboTimerCoroutine;

    private IEnumerator JumpCoroutine()
    {
        float jumpForce = 5f;
        currentState = PlayerState.Jumping;

        animator.ResetTrigger("Land");
        animator.SetTrigger("Jump");

        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        isOnLand = false;

        float jumpDuration = 0.1f; // 점프 애니메이션 지속 시간
        yield return new WaitForSeconds(jumpDuration);
        animator.ResetTrigger("Jump");

        if(currentState == PlayerState.Jumping)
            currentState = PlayerState.Falling;
    }

    private IEnumerator Attack1Routine()
    {   
        comboStep = 1;
        currentState = PlayerState.Attacking1;
        animator.SetTrigger("Attack1");
        yield return new WaitForSeconds(attackCooldown);

        currentState = PlayerState.Idle;

        if(comboTimerCoroutine != null)
            StopCoroutine(comboTimerCoroutine);

        comboTimerCoroutine = StartCoroutine(ComboTimer());
    }

    private IEnumerator Attack2Routine()
    {
        comboStep = 0;
        currentState = PlayerState.Attacking2;
        animator.SetTrigger("Attack2");
        yield return new WaitForSeconds(attackCooldown);

        currentState = PlayerState.Idle;
    }
        

    private IEnumerator HitCoroutine()
    {
        animator.SetTrigger("Hit");
        float hitTime = 0.5f;
        yield return new WaitForSeconds(hitTime);

        currentState = PlayerState.Idle;
    }

    private IEnumerator ComboTimer()
    {
        yield return new WaitForSeconds(comboMaxTime);

        comboStep = 0;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            Debug.Log("착지!");
            EventHub.Instance.RaiseEvent(new InGameStructs.PlayerLandedEvent());
            //
            isOnLand = true;
        }
    }

    private void DestroyPlayer()
    {
        Destroy(gameObject);
        EventHub.Instance.RaiseEvent(new InGameStructs.PlayerDiedPanelEvent());
    }
}
