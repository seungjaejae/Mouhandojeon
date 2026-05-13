using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "ScriptableObjects/EnemyData", order = 2)]
public class EnemyData : ScriptableObject
{
    public float moveSpeed;
    public float moveRange;
    public float moveDuration;
    public float sightRange;
    public float attackRange;
    public float waitTime;
    public float attackCooldown;
    public float maxHealth;
    public float damage;
    public float experiencePoint;
    
}
[System.Serializable]
public class CurrentEnemyData
{
     public float moveSpeed;
    public float maxHealth;
    public float damage;
    public float experiencePoint;

    public CurrentEnemyData(EnemyData originalData)
    {
        moveSpeed = originalData.moveSpeed;
        maxHealth = originalData.maxHealth;
        damage = originalData.damage;
        experiencePoint = originalData.experiencePoint;
    }

    public void ApplyStageBonus(int stage)
    {
        maxHealth *= 1 + (stage - 1 * 0.2f);
        damage *= 1 + (stage - 1 * 0.3f);
    }
}
