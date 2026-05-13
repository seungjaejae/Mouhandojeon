using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [SerializeField] private PlayerStats originalStats;
    public PlayerSaveData currentSavedData;
    [SerializeField] private string gameSceneName = "Menu";
    private int currentSaveSlot = 1;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    public void CreateNewGame()
    {
        currentSavedData = new PlayerSaveData ();
        
        currentSavedData.maxHealth = originalStats.maxHealth;
        currentSavedData.currentHp = originalStats.currentHp;
        currentSavedData.maxMagicPoint = originalStats.maxMagicPoint;
        currentSavedData.Level = originalStats.Level;
        currentSavedData.attackPoint = originalStats.attackPoint;
        currentSavedData.defensePoint = originalStats.defensePoint;
        currentSavedData.attackCooldown = originalStats.attackCooldown;
        currentSavedData.speed = originalStats.speed;
        currentSavedData.maxExp = originalStats.maxExp;

    }

    private void OnEnable ()
    {
        EventHub.Instance.RegisterEvent<InGameStructs.ExpUpEvent>(OnEnemyDied);
        EventHub.Instance.RegisterEvent<InGameStructs.GoToTitleEvent>(OnGoToTitle);
        EventHub.Instance.RegisterEvent<InGameStructs.GameSaveEvent>(OnSaveGame);
    }
    private void OnDisable ()
    {
        EventHub.Instance.UnregisterEvent<InGameStructs.ExpUpEvent>(OnEnemyDied);
        EventHub.Instance.UnregisterEvent<InGameStructs.GoToTitleEvent>(OnGoToTitle);
        EventHub.Instance.UnregisterEvent<InGameStructs.GameSaveEvent>(OnSaveGame);
    }

    private void OnEnemyDied (InGameStructs.ExpUpEvent evt)
    {
        currentSavedData.currentExp += evt.experiencePoint;

        if(currentSavedData.currentExp >= currentSavedData.maxExp)
        {
            EventHub.Instance.RaiseEvent(new InGameStructs.PlayerLevelUpEvent());
        }

        EventHub.Instance.RaiseEvent(new InGameStructs.PlayerInfoUpdateEvent());

        EventHub.Instance.RaiseEvent(new InGameStructs.UpdateGaugeEvent());
    }

    private void OnGoToTitle(InGameStructs.GoToTitleEvent evt)
    {
        currentSavedData = null;
        SceneManager.LoadScene(gameSceneName);
    }



    public void OnSaveGame(InGameStructs.GameSaveEvent evt)
    {
        currentSaveSlot = evt.saveSlot;
        SaveGame();
    }

    private void SaveGame()
    {
        currentSavedData.saveName = DateTime.Now.ToString("MM/dd HH:mm");
        string json = JsonUtility.ToJson(currentSavedData);

        string saveKey = $"SaveData_{currentSaveSlot}";

        PlayerPrefs.SetString(saveKey, json);
        PlayerPrefs.Save();

        Debug.Log($"{currentSaveSlot} 저장 완료");
    }

    public void LoadFromSlot(int slot)
    {
        string saveKey = $"SaveData_{slot}";

        if (!PlayerPrefs.HasKey(saveKey))
        {
            Debug.Log($"{slot}번 슬롯 데이터 없음");

            return;
        }

        string json = PlayerPrefs.GetString(saveKey);

        currentSavedData = JsonUtility.FromJson<PlayerSaveData>(json);

        Debug.Log($"{slot}번 슬롯 로드 완료");
    }
}
