using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SaveSlotButton : MonoBehaviour
{
    [SerializeField] private int slotNumber;
    [SerializeField] private TextMeshProUGUI slotText;

    private void Start()
    {
        RefreshUI();
    }
    
    private void OnEnable()
    {
        
        EventHub.Instance.RegisterEvent<InGameStructs.SaveTextUpdateEvent>(OnSaveTextUpdate);
    }

    private void OnDisable()
    {
        EventHub.Instance.UnregisterEvent<InGameStructs.SaveTextUpdateEvent>(OnSaveTextUpdate);
    }

    private void OnSaveTextUpdate(InGameStructs.SaveTextUpdateEvent evt)
    {
        string saveKey = $"SaveData_{slotNumber}";

        if (PlayerPrefs.HasKey(saveKey))
        {
            string json = PlayerPrefs.GetString(saveKey);
            PlayerSaveData data = JsonUtility.FromJson<PlayerSaveData>(json);

            slotText.text = $"<color=#00FF88>{data.saveName}</color>";
        }
        else
        {
            slotText.text = "EmptySlot";
        }
    }

    private void RefreshUI()
    {
        string saveKey = $"SaveData_{slotNumber}";

        if (PlayerPrefs.HasKey(saveKey))
        {
            string json = PlayerPrefs.GetString(saveKey);
            PlayerSaveData data = JsonUtility.FromJson<PlayerSaveData>(json);

            
            slotText.text = $"<color=#00FF88>{data.saveName}</color>";
        }
        else
        {
            slotText.text = "EmptySlot";
        }
    }

}
