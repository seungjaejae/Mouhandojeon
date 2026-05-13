using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuManager : MonoBehaviour
{
    [Header("MainMenu")]
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button loadGameButton;
    [SerializeField] private Button exitGameButton;
    [Space(3)]
    [Header("LoadGameMenu")]
    [SerializeField] private GameObject loads;
    [SerializeField] private List<TextMeshProUGUI> loadNames;
    [SerializeField] private Button load1;
    [SerializeField] private Button load2;
    [SerializeField] private Button load3;
    [SerializeField] private Button load4;
    [SerializeField] private Button load5;
    [SerializeField] private Button cancelButton;
    [Space(3)]
    [Header("AboutGame")]
    [SerializeField] private GameObject aboutGamePanel;
    [SerializeField] private TextMeshProUGUI saveNoText1;
    [SerializeField] private Button startGameButton;
    [SerializeField] private Button upgradePanelButton;
    [SerializeField] private Button backToMain;
    [Space(3)]
    [Header("Upgrade")]
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private TextMeshProUGUI saveNoText2;
    [SerializeField] private TextMeshProUGUI skillPoints;
    [SerializeField] private List<TextMeshProUGUI> upgradeFactors;
    [SerializeField] private List<Button> upgradeButtons;
    [SerializeField] private Button backToAboutGameButton;
    [Space(3)]
    [Header("Scene")]
    [SerializeField] private string gameSceneName = "InGame";

    private int saveNumber;

    private void Awake()
    {
        newGameButton.onClick.AddListener(OnClickNewGame);
        loadGameButton.onClick.AddListener(OnClickLoadGame);
        exitGameButton.onClick.AddListener(OnClickExit);
        load1.onClick.AddListener(OnClickLoad1);
        load2.onClick.AddListener(OnClickLoad2);
        load3.onClick.AddListener(OnClickLoad3);
        load4.onClick.AddListener(OnClickLoad4);
        load5.onClick.AddListener(OnClickLoad5);
        cancelButton.onClick.AddListener(OnClickCancel);

        startGameButton.onClick.AddListener(OnClickStartGame);
        upgradePanelButton.onClick.AddListener(OnClickUpgradePanel);
        backToMain.onClick.AddListener(OnClickBackToMain);

        upgradeButtons[0].onClick.AddListener(OnClickUpgradeHp);
        upgradeButtons[1].onClick.AddListener(OnClickUpgradeAp);
        upgradeButtons[2].onClick.AddListener(OnClickUpgradeDp);
        upgradeButtons[3].onClick.AddListener(OnClickUpgradeMs);
        backToAboutGameButton.onClick.AddListener(OnClickBackToAboutGame);



        loads.SetActive(false);
        aboutGamePanel.SetActive(false);
        upgradePanel.SetActive(false);
    }

    private void OnEnable()
    {
        EventHub.Instance.RegisterEvent<InGameStructs.CheckSkillPointEvent>(OnCheckSkillPoint);
    }
    private void OnDisable()
    {
        EventHub.Instance.UnregisterEvent<InGameStructs.CheckSkillPointEvent>(OnCheckSkillPoint);
    }

    private void OnCheckSkillPoint(InGameStructs.CheckSkillPointEvent evt)
    {
        if (GameManager.Instance.currentSavedData.skillPoint <= 0)
        {
            foreach (Button button in upgradeButtons)
            {
                button.interactable = false;
            }
        }
        else if (GameManager.Instance.currentSavedData.skillPoint > 0)
        {
            foreach (Button button in upgradeButtons)
            {
                button.interactable = true;
            }
        }
    }

    private void OnClickNewGame()
    {
        GameManager.Instance.CreateNewGame();
        SceneManager.LoadScene(gameSceneName);
    }

    private void OnClickLoadGame()
    {
        loads.SetActive(true);
    }

    private void OnClickExit()
    {
        //게임종료 기능 넣기
    }

    private void OnClickLoad1()
    {
        GameManager.Instance.LoadFromSlot(1);
        saveNumber = 1;
        saveNoText1.text = "Game1";

        aboutGamePanel.SetActive(true);
    }

    private void OnClickLoad2()
    {
        GameManager.Instance.LoadFromSlot(2);
        saveNumber = 2;
        saveNoText1.text = "Game2";

        aboutGamePanel.SetActive(true);
    }

    private void OnClickLoad3()
    {
        GameManager.Instance.LoadFromSlot(3);
        saveNumber = 3;
        saveNoText1.text = "Game3";

        aboutGamePanel.SetActive(true);
    }

    private void OnClickLoad4()
    {
        GameManager.Instance.LoadFromSlot(4);
        saveNumber = 4;
        saveNoText1.text = "Game4";

        aboutGamePanel.SetActive(true);
    }

    private void OnClickLoad5()
    {
        GameManager.Instance.LoadFromSlot(5);
        saveNumber = 5;
        saveNoText1.text = "Game5";

        aboutGamePanel.SetActive(true);
    }

    private void OnClickCancel()
    {
        loads.SetActive(false);
    }

    private void OnClickStartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }
    
    private void UpdateText(int saveNum)
    {
        saveNoText2.text = $"Game{saveNum}";

        skillPoints.text = $"SkillPoint = {GameManager.Instance.currentSavedData.skillPoint}";

        upgradeFactors[0].text = $"MaxHP = {GameManager.Instance.currentSavedData.maxHealth}";
        upgradeFactors[1].text = $"ATK = {GameManager.Instance.currentSavedData.attackPoint}";
        upgradeFactors[2].text = $"DEF = {GameManager.Instance.currentSavedData.defensePoint}";
        upgradeFactors[3].text = $"SPD = {GameManager.Instance.currentSavedData.speed}";

        EventHub.Instance.RaiseEvent(new InGameStructs.CheckSkillPointEvent());

        if(GameManager.Instance.currentSavedData.speed >= 7)
        {
            upgradeButtons[3].interactable = false;
        }
    }

    private void OnClickUpgradePanel()
    {
        upgradePanel.SetActive(true);
        UpdateText(saveNumber);
    }

    private void OnClickBackToMain()
    {
        aboutGamePanel.SetActive(false);
    }
    
    private void OnClickUpgradeHp()
    {
        EventHub.Instance.RaiseEvent(new InGameStructs.CheckSkillPointEvent());
        GameManager.Instance.currentSavedData.maxHealth *= 1.2f;
        GameManager.Instance.currentSavedData.skillPoint -= 1;

        skillPoints.text = $"SkillPoint = {GameManager.Instance.currentSavedData.skillPoint}";
        upgradeFactors[0].text = $"MaxHP = {GameManager.Instance.currentSavedData.maxHealth}";

        EventHub.Instance.RaiseEvent(new InGameStructs.UpdateGaugeEvent());
        EventHub.Instance.RaiseEvent(new InGameStructs.PlayerInfoUpdateEvent());
        EventHub.Instance.RaiseEvent(new InGameStructs.CheckSkillPointEvent());
    }

    private void OnClickUpgradeAp()
    {
        EventHub.Instance.RaiseEvent(new InGameStructs.CheckSkillPointEvent());
        GameManager.Instance.currentSavedData.attackPoint += GameManager.Instance.currentSavedData.attackPoint * 0.1f;
        GameManager.Instance.currentSavedData.skillPoint--;

        skillPoints.text = $"SkillPoint = {GameManager.Instance.currentSavedData.skillPoint}";
        upgradeFactors[1].text = $"ATK = {(int)GameManager.Instance.currentSavedData.attackPoint}";

        EventHub.Instance.RaiseEvent(new InGameStructs.UpdateGaugeEvent());
        EventHub.Instance.RaiseEvent(new InGameStructs.PlayerInfoUpdateEvent());
        EventHub.Instance.RaiseEvent(new InGameStructs.CheckSkillPointEvent());

    }
    private void OnClickUpgradeDp()
    {
        EventHub.Instance.RaiseEvent(new InGameStructs.CheckSkillPointEvent());
        GameManager.Instance.currentSavedData.defensePoint += GameManager.Instance.currentSavedData.defensePoint * 0.1f;
        GameManager.Instance.currentSavedData.skillPoint--;

        skillPoints.text = $"SkillPoint = {GameManager.Instance.currentSavedData.skillPoint}";
        upgradeFactors[2].text = $"DEF = {(int)GameManager.Instance.currentSavedData.defensePoint}";

        EventHub.Instance.RaiseEvent(new InGameStructs.UpdateGaugeEvent());
        EventHub.Instance.RaiseEvent(new InGameStructs.PlayerInfoUpdateEvent());
        EventHub.Instance.RaiseEvent(new InGameStructs.CheckSkillPointEvent());
    }

    private void OnClickUpgradeMs()
    {
        if(GameManager.Instance.currentSavedData.speed >= 7) return;
        EventHub.Instance.RaiseEvent(new InGameStructs.CheckSkillPointEvent());

        GameManager.Instance.currentSavedData.speed++;
        GameManager.Instance.currentSavedData.skillPoint--;

        skillPoints.text = $"SkillPoint = {GameManager.Instance.currentSavedData.skillPoint}";
        upgradeFactors[3].text = $"SPD = {GameManager.Instance.currentSavedData.speed}";

        
        EventHub.Instance.RaiseEvent(new InGameStructs.UpdateGaugeEvent());
        EventHub.Instance.RaiseEvent(new InGameStructs.PlayerInfoUpdateEvent());
        EventHub.Instance.RaiseEvent(new InGameStructs.CheckSkillPointEvent());
    }
    
    private void OnClickBackToAboutGame()
    {
        upgradePanel.SetActive(false);
    }
}
