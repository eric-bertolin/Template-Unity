using System;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
public class SaveData
{
   public Vector3 playerPosition;
   public List<ItemSaveData> itemSaveData;
   public List<ItemSaveData> HotbarSaveData;

   public List<ChestSaveData> chestSaveData;
   public List<QuestProgress> questProgressData;
   public List<string> handinQuestIDs;

   public int playerGold;

   public List<ShopInstanceData> shopStates = new();

}

[System.Serializable]

public class ChestSaveData
{
    public string chestID;
    public bool IsOpened;
}

[System.Serializable]

public class ShopInstanceData
{
    public string shopID;
    public List<shopItemData> stock = new();
}


[System.Serializable]

public class shopItemData
{
    public int itemID;
    public int quantity;
}
