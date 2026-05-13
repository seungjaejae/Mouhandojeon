using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{   public static UIManager Instance;
    [Header("Buttons")]
    [SerializeField] private Button saveButton;
    [SerializeField] private Button menuButton;
    [SerializeField] private Button exitGameButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button save1;
    [SerializeField] private Button save2;
    [SerializeField] private Button save3;
    [SerializeField] private Button save4;
    [SerializeField] private Button save5;
    [SerializeField] private Button infoButton;
    [SerializeField] private Button infoBack;
    [SerializeField] private Button diedButton;
    
    [Space(3)]
    [Header("Panels")]

    [SerializeField] private GameObject menu;
    [SerializeField] private GameObject saveMenu;
    [SerializeField] private GameObject info;
    [SerializeField] private GameObject diedPanel;

    [Space(3)]
    [Header("Guages")]
    [SerializeField] private Slider hpGauge;
    [SerializeField] private Slider expGauge;
    [SerializeField] private Slider bossHpGauge;

    [Space(3)]
    [Header("Text")]
    [SerializeField] private List<TextMeshProUGUI> playerInfo;
    [SerializeField] private List<TextMeshProUGUI> saveText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI stageText;
    [SerializeField] private TextMeshProUGUI diedText;

    private bool menuIsOn;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        menu.SetActive(false);
        saveMenu.SetActive(false);
        info.SetActive(false);
        bossHpGauge.gameObject.SetActive(false);
        diedPanel.gameObject.SetActive(false);

        EventHub.Instance.RaiseEvent(new InGameStructs.PlayerInfoUpdateEvent());
    }

     private void OnEnable ()
    {
        saveButton.onClick.AddListener(OnClickSaveButton);
        exitGameButton.onClick.AddListener(OnClickExit);
        menuButton.onClick.AddListener(OnClickMenuButton);
        closeButton.onClick.AddListener(OnClickCloseButton);
        backButton.onClick.AddListener(OnClickBackButton);
        save1.onClick.AddListener(OnClickSave1);
        save2.onClick.AddListener(OnClickSave2);
        save3.onClick.AddListener(OnClickSave3);
        save4.onClick.AddListener(OnClickSave4);
        save5.onClick.AddListener(OnClickSave5);
        infoButton.onClick.AddListener(OnClickPlayerInfo);
        infoBack.onClick.AddListener(OnClickPlayerInfoBack);
        diedButton.onClick.AddListener(OnClickDiedButton);

        EventHub.Instance.RegisterEvent<InGameStructs.PlayerInfoUpdateEvent>(OnPlayerInfoUpdate);
        EventHub.Instance.RegisterEvent<InGameStructs.UpdateGaugeEvent>(OnUpdateGauge);
        EventHub.Instance.RegisterEvent<InGameStructs.ESCPushedEvent>(OnEscPushed);
        EventHub.Instance.RegisterEvent<InGameStructs.BossSpawnEvent>(OnBossSpawn);
        EventHub.Instance.RegisterEvent<InGameStructs.UpdateBossHealthEvent>(OnUpdateBossHealth);
        EventHub.Instance.RegisterEvent<InGameStructs.BossHpRemoveEvent>(OnBossHpRemove);
        EventHub.Instance.RegisterEvent<InGameStructs.StageTextUpdateEvent>(OnStageTextUpdate);
        EventHub.Instance.RegisterEvent<InGameStructs.PlayerDiedPanelEvent>(OnPlayerDiedPanel);

    }
    private void OnDisable()
    {
        saveButton.onClick.RemoveListener(OnClickSaveButton);
        exitGameButton.onClick.RemoveListener(OnClickExit);
        menuButton.onClick.RemoveListener(OnClickMenuButton);
        closeButton.onClick.RemoveListener(OnClickCloseButton);
        backButton.onClick.RemoveListener(OnClickBackButton);
        save1.onClick.RemoveListener(OnClickSave1);
        save2.onClick.RemoveListener(OnClickSave2);
        save3.onClick.RemoveListener(OnClickSave3);
        save4.onClick.RemoveListener(OnClickSave4);
        save5.onClick.RemoveListener(OnClickSave5);
        infoButton.onClick.RemoveListener(OnClickPlayerInfo);
        infoBack.onClick.RemoveListener(OnClickPlayerInfoBack);
        diedButton.onClick.RemoveListener(OnClickDiedButton);

        EventHub.Instance.UnregisterEvent<InGameStructs.PlayerInfoUpdateEvent>(OnPlayerInfoUpdate);
        EventHub.Instance.UnregisterEvent<InGameStructs.UpdateGaugeEvent>(OnUpdateGauge);
        EventHub.Instance.UnregisterEvent<InGameStructs.ESCPushedEvent>(OnEscPushed);
        EventHub.Instance.UnregisterEvent<InGameStructs.BossSpawnEvent>(OnBossSpawn);
        EventHub.Instance.UnregisterEvent<InGameStructs.UpdateBossHealthEvent>(OnUpdateBossHealth);
        EventHub.Instance.UnregisterEvent<InGameStructs.BossHpRemoveEvent>(OnBossHpRemove);
        EventHub.Instance.UnregisterEvent<InGameStructs.StageTextUpdateEvent>(OnStageTextUpdate);
        EventHub.Instance.UnregisterEvent<InGameStructs.PlayerDiedPanelEvent>(OnPlayerDiedPanel);
    }

        private void OnClickMenuButton()
    {
        menu.SetActive(true);
        saveMenu.SetActive(false);
        info.SetActive(false);
        menuIsOn = true;
    }

    private void OnClickSaveButton()
    {
        saveMenu.SetActive(true);
    }

    private void OnClickExit()
    {
        EventHub.Instance.RaiseEvent(new InGameStructs.GoToTitleEvent());
    }

    private void OnClickCloseButton()
    {
        menu.SetActive(false);
        menuIsOn = false;
    }

    private void OnClickBackButton()
    {
        saveMenu.SetActive(false);
    }

    private void OnClickSave1()
    {
        EventHub.Instance.RaiseEvent(new InGameStructs.GameSaveEvent(1));
        EventHub.Instance.RaiseEvent(new InGameStructs.SaveTextUpdateEvent());
    }

    private void OnClickSave2()
    {
        EventHub.Instance.RaiseEvent(new InGameStructs.GameSaveEvent(2));
        EventHub.Instance.RaiseEvent(new InGameStructs.SaveTextUpdateEvent());
    }

    private void OnClickSave3()
    {
        EventHub.Instance.RaiseEvent(new InGameStructs.GameSaveEvent(3));
        EventHub.Instance.RaiseEvent(new InGameStructs.SaveTextUpdateEvent());
    }

    private void OnClickSave4()
    {
        EventHub.Instance.RaiseEvent(new InGameStructs.GameSaveEvent(4));
        EventHub.Instance.RaiseEvent(new InGameStructs.SaveTextUpdateEvent());
    }

    private void OnClickSave5()
    {
        EventHub.Instance.RaiseEvent(new InGameStructs.GameSaveEvent(5));
        EventHub.Instance.RaiseEvent(new InGameStructs.SaveTextUpdateEvent());
    }

    private void OnClickPlayerInfo()
    {
        info.SetActive(true);
    }

    private void OnClickPlayerInfoBack()
    {
        info.SetActive(false);
    }

    private void OnClickDiedButton()
    {
        EventHub.Instance.RaiseEvent(new InGameStructs.FinishGameEvent());
    }

    private void OnPlayerInfoUpdate(InGameStructs.PlayerInfoUpdateEvent evt)
    {
        playerInfo[0].text = $"Level : {GameManager.Instance.currentSavedData.Level}";
        playerInfo[1].text = $"EXP : {GameManager.Instance.currentSavedData.currentExp}/{GameManager.Instance.currentSavedData.maxExp}";
        playerInfo[2].text = $"HP : {GameManager.Instance.currentSavedData.currentHp}/{GameManager.Instance.currentSavedData.maxHealth}";
        playerInfo[3].text = $"AP : {GameManager.Instance.currentSavedData.attackPoint}";
        playerInfo[4].text = $"DP : {GameManager.Instance.currentSavedData.defensePoint}";
        playerInfo[5].text = $"Move Speed :{GameManager.Instance.currentSavedData.speed}";
        levelText.text = $"Level : {GameManager.Instance.currentSavedData.Level}";
    }

    private void OnUpdateGauge(InGameStructs.UpdateGaugeEvent evt)
    {
        hpGauge.value = 
        GameManager.Instance.currentSavedData.currentHp /
        GameManager.Instance.currentSavedData.maxHealth;

        expGauge.value =
        GameManager.Instance.currentSavedData.currentExp /
        GameManager.Instance.currentSavedData.maxExp;
    }
    private void OnEscPushed(InGameStructs.ESCPushedEvent evt)
    {
        if(!menuIsOn)
            OnClickMenuButton();
        else if(menuIsOn)
            OnClickCloseButton();
    }

    private void OnBossSpawn(InGameStructs.BossSpawnEvent evt)
    {
        bossHpGauge.gameObject.SetActive(true);
    }

    private void OnUpdateBossHealth(InGameStructs.UpdateBossHealthEvent evt)
    {
        bossHpGauge.value = evt.currentHp / evt.maxHp;
    }

    private void OnBossHpRemove(InGameStructs.BossHpRemoveEvent evt)
    {
        bossHpGauge.gameObject.SetActive(false);
    }

    private void OnStageTextUpdate(InGameStructs.StageTextUpdateEvent evt)
    {
        stageText.text = $"Stage {evt.currentStage + 1}";
    }

    private void OnPlayerDiedPanel(InGameStructs.PlayerDiedPanelEvent evt)
    {
        diedPanel.SetActive(true);
        diedText.text = $"You died";
    }

}
