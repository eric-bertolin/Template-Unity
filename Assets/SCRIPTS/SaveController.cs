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
    public static SaveController Instance{get; set;}
    private HotbarController hotbarController;
    private Crate[] crates;
    private ShopNPC[] shops;
    private NPC[] nPCs;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitializeComponents();
        LoadGame();
        
    }
    
    void Awake()
    {
        if (Instance ==  null) Instance = this;
        else Destroy(gameObject);
    }

    private void InitializeComponents()
    {
        saveLocation = Path.Combine(Application.persistentDataPath, "saveData.json");
        inventoryController = FindAnyObjectByType<InventoryController>();
        hotbarController = FindAnyObjectByType<HotbarController>();
        crates = FindObjectsByType<Crate>(FindObjectsSortMode.None);
        shops = FindObjectsByType<ShopNPC>(FindObjectsSortMode.None);
    }
    public void SaveGame()
    {
        SaveData saveData = new SaveData
        {
            playerPosition = GameObject.FindGameObjectWithTag("Player").transform.position,
            itemSaveData = inventoryController.GetInventoryItems(),
           // HotbarSaveData = hotbarController.GetHotbarItems(),
            chestSaveData = GetChestState(),
            questProgressData = QuestController.Instance.activeQuests,
            handinQuestIDs = QuestController.Instance.handInQuestID,
            playerGold = CurrencyController.Instance.GetGold(),
            shopStates = GetShopStates(),
        };
        File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData));
        
    }

    private List<ShopInstanceData> GetShopStates()
    {
        List<ShopInstanceData> shopStates = new List<ShopInstanceData>();
        foreach(var shop in shops)
        {
            ShopInstanceData shopData = new ShopInstanceData
            {
                shopID = shop.shopID,
                stock = new List<shopItemData>()
            };

            foreach(var stockItem in shop.GetCurrentStock())
            {
                shopData.stock.Add(new shopItemData
                {
                    itemID = stockItem.itemID,
                    quantity = stockItem.quantity
                });
            }

            shopStates.Add(shopData);
        }

        return shopStates;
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

    private void LoadShopStates(List<ShopInstanceData> shopStates)
    {
        if(shopStates == null) return;
        foreach(var shop in shops)
        {
            ShopInstanceData shopData = shopStates.FirstOrDefault(s => s.shopID == shop.shopID);

            if(shopData != null)
            {
                List<ShopNPC.ShopStockItem> loadedStock = new List<ShopNPC.ShopStockItem>();
                foreach(var itemData in shopData.stock)
                {
                    loadedStock.Add(new ShopNPC.ShopStockItem
                    {
                        itemID = itemData.itemID,
                        quantity = itemData.quantity
                    });
                }

                shop.SetStock(loadedStock);
            }
        }
    }

    public void LoadGame()
    {
        if(File.Exists(saveLocation))
        {
            SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));
            inventoryController.SetInventoryItems(saveData.itemSaveData);
           // hotbarController.SetHotbarItems(saveData.HotbarSaveData);
            LoadChestStates(saveData.chestSaveData);
            LoadShopStates(saveData.shopStates);
            CurrencyController.Instance.SetGold(saveData.playerGold);
            QuestController.Instance.LoadQuestProgress(saveData.questProgressData);
            QuestController.Instance.handInQuestID = saveData.handinQuestIDs;
            GameObject.FindGameObjectWithTag("Player").transform.position = saveData.playerPosition;
        }
        else
        {
            SaveGame();
            
//            inventoryController.SetInventoryItems(new List<ItemSaveData>());

//            hotbarController.SetHotbarItems(new List<ItemSaveData>());
        }
    }
}
