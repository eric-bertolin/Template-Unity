using System;
using System.Collections.Generic;
using UnityEngine;

public class QuestController : MonoBehaviour
{
    public static QuestController Instance {get; private set;}
    public List<QuestProgress> activeQuests = new();
    public QuestUI questUI;
    public List<string> handInQuestID = new();
    private void Awake()
    {
        if(Instance == null) Instance = this;
        else Destroy(gameObject);

        questUI = FindAnyObjectByType<QuestUI>();
        InventoryController.Instance.OnInventoryChanged += CheckInventoryForQuests;
    }

    public void AcceptQuest(Quest quest)
    {
        if(IsQuestActive(quest.questID)) return;
        activeQuests.Add(new QuestProgress(quest));
        CheckInventoryForQuests();
        questUI.UpdateQuestUI();
    }

    public bool IsQuestActive(string questID) => activeQuests.Exists(q => q.QuestID == questID);
    
    public void CheckInventoryForQuests()
    {
        Dictionary<int,int> itemCounts = InventoryController.Instance.GetItemCounts();

        foreach(QuestProgress quest in activeQuests)
        {
            foreach(QuestObjective questObjective in quest.objectives)
            {
                if(questObjective.type != objectiveType.CollectItem) continue;
                if(!int.TryParse(questObjective.objectiveID, out int itemID)) continue;
                int newAmount = itemCounts.TryGetValue(itemID, out int count) ? Mathf.Min(count, questObjective.requiredAmount) : 0;
                if(questObjective.currentAmount != newAmount)
                {
                    questObjective.currentAmount = newAmount;
                }
            }
        }

        questUI.UpdateQuestUI();
    }

    public bool IsQuestCompleted(string questID)
    {
        QuestProgress quest = activeQuests.Find(q => q.QuestID == questID);
        return quest != null && quest.objectives.TrueForAll(o => o.IsCompleted);
    }

    public void HandInQuest(string questID)
    {
        if (!RemoveRequiredItemsFromInventory(questID))
        {
           // Debug.Log("Itens Faltando");
            return;
        }
        QuestProgress quest = activeQuests.Find(q => q.QuestID == questID);
        if(quest != null)
        {
            handInQuestID.Add(questID);
            activeQuests.Remove(quest);
            questUI.UpdateQuestUI();
        }
    }

    public bool isQuestHandedIn(string questID)
    {
        return handInQuestID.Contains(questID);
    }

    public bool RemoveRequiredItemsFromInventory(string questID)
    {
        QuestProgress quest = activeQuests.Find(q => q.QuestID == questID);
        if(quest == null) {Debug.Log("esse");return false;}

        Dictionary<int,int> requiredItems = new();

        foreach(QuestObjective objective in quest.objectives)
        {
            if(objective.type == objectiveType.CollectItem && int.TryParse(objective.objectiveID, out int itemId))
            {
                //Debug.Log(objective.type);
                requiredItems[itemId] = objective.requiredAmount;
            }
            else return true;
        }

        Dictionary<int,int> itemCounts = InventoryController.Instance.GetItemCounts();
        foreach(var item in requiredItems)
        {
            if(itemCounts.GetValueOrDefault(item.Key)< item.Value)
            {
                //Debug.Log("aqui!!");
                return false;
            }
        }
        foreach(var itemRequirement in requiredItems)
        {
            InventoryController.Instance.RemoveItemsFromInventory(itemRequirement.Key, itemRequirement.Value);
        }
        return true;
    }

    public void LoadQuestProgress(List<QuestProgress> savedQuests)
    {
        activeQuests = savedQuests ?? new();
        CheckInventoryForQuests();
        questUI.UpdateQuestUI();
    }
}
