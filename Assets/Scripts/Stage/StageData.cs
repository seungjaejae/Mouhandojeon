using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "StageData", menuName = "ScriptableObjects/StageData", order = 3)]
[System.Serializable]
public class StageData : ScriptableObject
{
    public float duration;
    public int maxEnemyCount;
    public float spawnDelay;
    public bool hasBoss;
}

