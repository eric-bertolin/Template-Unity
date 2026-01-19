using System.Collections.Generic;
using UnityEngine;

public class ItemDictionary : MonoBehaviour
{
    public List<Item> itemPrefab;
    private Dictionary<int, GameObject> itemDictionary;

    private void Awake()
    {
        itemDictionary = new Dictionary<int, GameObject>();

        //AutoIncrementIds
        for(int i = 0; i< itemPrefab.Count; i++)
        {
            if(itemPrefab[i] != null)
            {
                itemPrefab[i].ID = i+1;
            }
        }

        foreach(Item item in itemPrefab)
        {
            itemDictionary[item.ID] = item.gameObject;
        }
    }

   public GameObject GetItemPrefab(int itemID)
    {
        itemDictionary.TryGetValue(itemID, out GameObject prefab);
        if(prefab == null)
        {
            Debug.LogWarning($"Item with ID {itemID} not found in dictionary");
        }
        return prefab;
    }
}
