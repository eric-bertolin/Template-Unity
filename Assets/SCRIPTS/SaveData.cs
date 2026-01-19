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

}

[System.Serializable]

public class ChestSaveData
{
    public string chestID;
    public bool IsOpened;
}