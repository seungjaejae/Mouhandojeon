using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss : MonoBehaviour
{
    [SerializeField] private float maxHp;
    [SerializeField] private float damage;
    [SerializeField] private float skillDamage;
    [SerializeField] private float experiencePoint;

    [SerializeField] private Collider2D col;
    [SerializeField] private Collider2D hitBoxCol;
    [SerializeField] private List<Collider2D> skillHitBoxCols;
    private float currentHp;
    private bool canHit = true;
    private bool thisDamaged = false;

    private void Start()
    {
        currentHp = maxHp;
        EventHub.Instance.RaiseEvent(new InGameStructs.UpdateBossHealthEvent(currentHp, maxHp));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;
        if (!canHit) return;
        if (collision.IsTouching(hitBoxCol))
        {
            canHit = false;
            Invoke(nameof(ResetCanHit), 0.5f);
            Vector2 pushDirection = (collision.transform.position - transform.position).normalized;

            EventHub.Instance.RaiseEvent(new InGameStructs.PlayerHitEvent(pushDirection));

            EventHub.Instance.RaiseEvent(new InGameStructs.EnemyHitPlayerEvent(damage));

        }

        foreach(Collider2D colli in skillHitBoxCols)
        {
            if (collision.IsTouching(colli))
            {
                canHit = false;
                Vector2 pushDirection = (collision.transform.position - transform.position).normalized;

                EventHub.Instance.RaiseEvent(new InGameStructs.PlayerHitEvent(pushDirection));

                EventHub.Instance.RaiseEvent(new InGameStructs.EnemyHitPlayerEvent(damage));

                EventHub.Instance.RaiseEvent(new InGameStructs.ExpUpEvent(experiencePoint));

            }
        }
    }
    
    public void TakeDamage(float damage)
    {
        if (thisDamaged == true) return;

        currentHp -= damage;
        thisDamaged = true;
        Debug.Log($"{gameObject.name} 직접 타격됨! HP : {currentHp}");
        EventHub.Instance.RaiseEvent(new InGameStructs.BossGotHitEvent());
        EventHub.Instance.RaiseEvent(new InGameStructs.UpdateBossHealthEvent(currentHp,maxHp));
        
        if(currentHp <= 0)
        {
            EventHub.Instance.RaiseEvent(new InGameStructs.ExpUpEvent(experiencePoint));

            EventHub.Instance.RaiseEvent(new InGameStructs.EnemyDiedCallEvent());

            EventHub.Instance.RaiseEvent(new InGameStructs.BossDiedEvent());
            
            EventHub.Instance.RaiseEvent(new InGameStructs.BossHpRemoveEvent());
        }
    }

    private void ResetHit()
    {
        thisDamaged = false;
    }
    
    private void ResetCanHit()
    {
        canHit = true;
    }

    private void BossDestroy()
    {
        Destroy(gameObject);
    }
}
