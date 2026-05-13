using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private EnemyData enemyData;
    public CurrentEnemyData currentEnemyData;
    private EnemyMovements movements;
    private float experiencePoint;

    private bool thisDamaged = false;

    private bool canHit;

    [SerializeField] private Collider2D hitBoxCollider;

    private void Awake()
    {
        movements = GetComponent<EnemyMovements>();
    }
    private float currentHp;
    private float damage;
    private EnemyState currentState;

    void Start()
    {
        currentEnemyData = new CurrentEnemyData(enemyData);
        currentEnemyData.ApplyStageBonus(StageManager.Instance.CurrentStage);

        currentHp = currentEnemyData.maxHealth;
        experiencePoint = currentEnemyData.experiencePoint;
        damage = currentEnemyData.damage;

        canHit = true;

    }

    private void OnEnable()
    {
        EventHub.Instance.RegisterEvent<InGameStructs.EnemyCanHitEvent>(OnPlayerCanHit);
    }
    
    private void OnDisable()
    {
        
        EventHub.Instance.UnregisterEvent<InGameStructs.EnemyCanHitEvent>(OnPlayerCanHit);
    }


    private void OnPlayerCanHit(InGameStructs.EnemyCanHitEvent evt)
    {
        canHit = evt.canHit;
    }

    public void TakeDamage (float damage)
    {
        if (currentState == EnemyState.Die) return;
        if (thisDamaged == true) return;


        currentHp -= damage;
        Debug.Log($"{gameObject.name} 직접 타격됨! HP : {currentHp}");
        thisDamaged = true;
        
        if (currentHp <= 0)
        {
           movements.PlayDie();
           EventHub.Instance.RaiseEvent(new InGameStructs.ExpUpEvent(experiencePoint));
           Debug.Log($"경험치 {experiencePoint} 획득!");
           EventHub.Instance.RaiseEvent(new InGameStructs.EnemyDiedCallEvent(1));
        }
        else
        {
            movements.PlayHit();
        }
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (canHit == false) return;

        if(!collision.CompareTag("Player")) return;

        if (collision.IsTouching(hitBoxCollider))
        {
            canHit = false;
            
            Vector2 pushDirection = (collision.transform.position - transform.position).normalized;

            EventHub.Instance.RaiseEvent(new InGameStructs.PlayerHitEvent(pushDirection));

            EventHub.Instance.RaiseEvent(new InGameStructs.EnemyHitPlayerEvent(damage));
        }
    }

    private void EnemyDestroy()
    {
        Destroy(gameObject);
    }

    private void ResetHit()
    {
        thisDamaged = false;
    }

}
