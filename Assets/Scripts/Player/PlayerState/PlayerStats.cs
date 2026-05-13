using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "ScriptableObjects/PlayerStats", order = 1)]
public class PlayerStats : ScriptableObject
{
    public string saveName;
    public float maxHealth;
    public float currentHp;
    public float maxMagicPoint;
    public float Level;
    public float attackPoint;
    public float defensePoint;
    public float attackCooldown;
    public float speed;
    public float maxExp;
    public float currentExp;
    public int skillPoint;
}

[System.Serializable]
public class PlayerSaveData
{
    public string saveName;
    public float maxHealth;
    public float currentHp;
    public float maxMagicPoint;
    public float Level;
    public float attackPoint;
    public float defensePoint;
    public float attackCooldown;
    public float speed;
    public float maxExp;
    public float currentExp;
    public int skillPoint;
}
