using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    private PlayerSaveData currentSaveData;
    private float maxHp;
    private float currentHp;
    private float attackPoint;
    private float defensePoint;
    private float level;
    private bool isDied = false;

    [SerializeField] private Collider2D hitBoxCollider;

    private void Awake()
    {
        currentSaveData = GameManager.Instance.currentSavedData;
    }
    private void Start()
    {
        Initialize();

        currentHp = maxHp;
        currentSaveData.currentHp = currentHp;
        EventHub.Instance.RegisterEvent<InGameStructs.PlayerGotDamageEvent>(OnPlayerGotDamage);
        EventHub.Instance.RegisterEvent<InGameStructs.EnemyHitPlayerEvent>(OnEnemyHitPlayer);
        EventHub.Instance.RegisterEvent<InGameStructs.PlayerLevelUpEvent>(OnPlayerLevelUp);
        EventHub.Instance.RaiseEvent(new InGameStructs.UpdateGaugeEvent());
    }

    private void OnDisable()
    {
        EventHub.Instance.UnregisterEvent<InGameStructs.PlayerGotDamageEvent>(OnPlayerGotDamage);
        EventHub.Instance.UnregisterEvent<InGameStructs.EnemyHitPlayerEvent>(OnEnemyHitPlayer);
        EventHub.Instance.UnregisterEvent<InGameStructs.PlayerLevelUpEvent>(OnPlayerLevelUp);
    }

    private void Initialize()
    {
        maxHp = currentSaveData.maxHealth;
        attackPoint = currentSaveData.attackPoint;
        defensePoint = currentSaveData.defensePoint;
        level = currentSaveData.Level;

        isDied = false;
    }

    private void OnPlayerGotDamage(InGameStructs.PlayerGotDamageEvent evt)
    {
        if (isDied) return;
        if (currentHp <= 0) return;

        float finalDamage = Mathf.Max(1, evt.damage - defensePoint);

        currentHp -= finalDamage;

        if (currentHp < 0)
        {
            currentHp = 0;
        }

        currentSaveData.currentHp = currentHp;

        Debug.Log($"아야! {finalDamage} 데미지를 입었다!");

        if (currentHp <= 0)
        {
            isDied = true;
            EventHub.Instance.RaiseEvent(new InGameStructs.EnemyCanHitEvent(false));
            EventHub.Instance.RaiseEvent(new InGameStructs.PlayerDiedEvent());
        }

        EventHub.Instance.RaiseEvent(new InGameStructs.PlayerInfoUpdateEvent());
        EventHub.Instance.RaiseEvent(new InGameStructs.UpdateGaugeEvent());
    }

    private void OnEnemyHitPlayer(InGameStructs.EnemyHitPlayerEvent evt)
    {
        EventHub.Instance.RaiseEvent(new InGameStructs.PlayerGotDamageEvent(evt.damage));
    }

    private void OnPlayerLevelUp(InGameStructs.PlayerLevelUpEvent evt)
    {
        GameManager.Instance.currentSavedData.Level++;
        float restExp = GameManager.Instance.currentSavedData.currentExp - GameManager.Instance.currentSavedData.maxExp;
        GameManager.Instance.currentSavedData.currentExp = restExp;

        Debug.Log($"레벨 업! 현재 레벨 : {GameManager.Instance.currentSavedData.Level}");
        GameManager.Instance.currentSavedData.skillPoint += 5;
        GameManager.Instance.currentSavedData.currentHp = GameManager.Instance.currentSavedData.maxHealth;

        currentHp = GameManager.Instance.currentSavedData.currentHp;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Enemy") && !collision.CompareTag("Boss")) return;

        if (collision.CompareTag("Enemy") && collision.IsTouching(hitBoxCollider))
        {
            Enemy enemy = collision.GetComponentInParent<Enemy>();
            if (enemy == null) return;

            enemy.TakeDamage(attackPoint);
        }
        else if (collision.CompareTag("Boss") && collision.IsTouching(hitBoxCollider))
        {
            Boss boss = collision.GetComponentInParent<Boss>();
            if (boss == null) return;

            boss.TakeDamage(attackPoint);
        }
    }

    private void CanBeHitAgain()
    {
        EventHub.Instance.RaiseEvent(new InGameStructs.EnemyCanHitEvent(true));
    }
}