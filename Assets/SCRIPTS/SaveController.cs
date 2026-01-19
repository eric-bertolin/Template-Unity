using System.IO;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.EventSystems;
using System.Collections;

public class SaveController : MonoBehaviour
{
    private string saveLocation;
    private InventoryController inventoryController;

    private HotbarController hotbarController;
    private Crate[] crates;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitializeComponents();
        LoadGame();
        
    }

    private void InitializeComponents()
    {
        saveLocation = Path.Combine(Application.persistentDataPath, "saveData.json");
        inventoryController = FindAnyObjectByType<InventoryController>();
        hotbarController = FindAnyObjectByType<HotbarController>();
        crates = FindObjectsOfType<Crate>();
    }
    public void SaveGame()
    {
        SaveData saveData = new SaveData
        {
            playerPosition = GameObject.FindGameObjectWithTag("Player").transform.position,
            itemSaveData = inventoryController.GetInventoryItems(),
            HotbarSaveData = hotbarController.GetHotbarItems(),
            chestSaveData = GetChestState(),
            questProgressData = QuestController.Instance.activeQuests,
            handinQuestIDs = QuestController.Instance.handInQuestID
        };
        File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData));
        
    }

    private List<ChestSaveData> GetChestState()
    {
        List<ChestSaveData> chestStates = new List<ChestSaveData>();
        foreach(Crate crate in crates)
        {
            ChestSaveData chestSaveData = new ChestSaveData
            {
            chestID = crate.ChestID,
            IsOpened = crate.IsOpened
            };
            chestStates.Add(chestSaveData);
        }
        return chestStates;
    }

    private void LoadChestStates(List<ChestSaveData> chestStates)
    {
        foreach(Crate crate in crates)
        {
           ChestSaveData chestSaveData = chestStates.FirstOrDefault(c => c.chestID == crate.ChestID);
           if(chestSaveData != null)
            {
                crate.SetOpened(chestSaveData.IsOpened);
            }
        }
    }

       public void LoadGame()
    {
        if(File.Exists(saveLocation))
        {
            SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));
            GameObject.FindGameObjectWithTag("Player").transform.position = saveData.playerPosition;
            inventoryController.SetInventoryItems(saveData.itemSaveData);
            hotbarController.SetHotbarItems(saveData.HotbarSaveData);
            LoadChestStates(saveData.chestSaveData);
            QuestController.Instance.LoadQuestProgress(saveData.questProgressData);
            QuestController.Instance.handInQuestID = saveData.handinQuestIDs;
        }
        else
        {
            SaveGame();
            
            inventoryController.SetInventoryItems(new List<ItemSaveData>());

            hotbarController.SetHotbarItems(new List<ItemSaveData>());
        }
    }
}
