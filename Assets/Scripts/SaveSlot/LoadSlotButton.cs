using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LoadSlotButton : MonoBehaviour
{
    [SerializeField] private int slotNumber;
    [SerializeField] private TextMeshProUGUI slotText;

    private void Start()
    {
        RefreshUI();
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
