using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class StageManager : MonoBehaviour
{
    public static StageManager Instance;
    public StageState state;
    public int CurrentStage => currentStage;
    [SerializeField] private List<StageData> stages;
    [SerializeField] private List<GameObject> enemies;
    [SerializeField] private GameObject boss;

    public Transform bossStart;

    [SerializeField] private int enemyCount = 0;
    [SerializeField] private int enemySpawned = 0;
    [SerializeField] private int maxEnemyCount;
    [SerializeField] private int currentStage = 1;
    [SerializeField] private float stageTimer = 0f;
    [SerializeField] private float duration = 60f;
    [SerializeField] private bool bossSpawned = false;
    [SerializeField] private float spawnDelay;
    [SerializeField] private int stageNum = 0;

    private Coroutine stageCoroutine;
    private string gameSceneName = "Menu";

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        EventHub.Instance.RegisterEvent<InGameStructs.EnemyDiedCallEvent>(OnEnemyDiedCall);
        EventHub.Instance.RegisterEvent<InGameStructs.StageClearEvent>(OnStageClear);
        EventHub.Instance.RegisterEvent<InGameStructs.FinishGameEvent>(OnFinishGame);

        stageCoroutine = StartCoroutine(StageCoroutine(stageNum));
    }

    private void OnDisable()
    {
        EventHub.Instance.UnregisterEvent<InGameStructs.EnemyDiedCallEvent>(OnEnemyDiedCall);
        EventHub.Instance.UnregisterEvent<InGameStructs.StageClearEvent>(OnStageClear);
        EventHub.Instance.UnregisterEvent<InGameStructs.FinishGameEvent>(OnFinishGame);
    }

    private void OnEnemyDiedCall(InGameStructs.EnemyDiedCallEvent evt)
    {
        enemyCount -= evt.enemyCount;
        EventHub.Instance.RaiseEvent(new InGameStructs.StageClearEvent());
    }

    private void OnStageClear(InGameStructs.StageClearEvent evt)
    {
        if (state != StageState.Playing && state != StageState.Boss) return;

        if (enemyCount <= 0 && !stages[stageNum].hasBoss)
        {
            state = StageState.StageClear;
            if (stageCoroutine != null)
            {
                stageNum++; 
                StopCoroutine(stageCoroutine); 
                enemySpawned = 0;
            }

            stageCoroutine = StartCoroutine(StageCoroutine(stageNum));
        }
        else if (stages[stageNum].hasBoss && !bossSpawned)
        {
            state = StageState.StageClear;

            if (stageCoroutine != null)
            {
                stageNum++;
                StopCoroutine(stageCoroutine); 
                enemySpawned = 0;
            }

            stageCoroutine = StartCoroutine(StageCoroutine(stageNum));
            bossSpawned = true;
        }
        else
        {
            Debug.Log($"남은 적이 아직 있습니다.{enemyCount}");
        }
    }
    
    private void OnFinishGame(InGameStructs.FinishGameEvent evt)
    {
        SceneManager.LoadScene(gameSceneName);
        EventHub.Instance.RaiseEvent(new InGameStructs.GameSaveEvent(1));
    }

    private IEnumerator StageCoroutine(int stage)
    {
        duration = stages[stage].duration;
        maxEnemyCount = stages[stage].maxEnemyCount;
        spawnDelay = stages[stage].spawnDelay;

        EventHub.Instance.RaiseEvent(new InGameStructs.StageTextUpdateEvent(stageNum));

        yield return null;

        if (!stages[stage].hasBoss)
        {
            state = StageState.Playing;
            while(enemySpawned < maxEnemyCount)
            {
                yield return new WaitForSeconds(spawnDelay);
                Instantiate(enemies[Random.Range(0, enemies.Count)]);
                enemyCount++;
                enemySpawned++;
            }
        }
        else
        {
            state = StageState.Boss;
            Instantiate(boss, bossStart.position, Quaternion.identity);
            bossSpawned = true;
            EventHub.Instance.RaiseEvent(new InGameStructs.BossSpawnEvent());
        }
    }
}
