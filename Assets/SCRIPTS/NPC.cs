using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.Rendering;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.UI;


public class NPC : MonoBehaviour, IInteractible
{
    public NPCDialogue dialogueData;
    private DialogueController dialogueUI;
    private int dialogueIndex;
    private bool isTyping, isDialogueActive;

    [SerializeField] private String SceneName;

    public enum QuestState{ NotStarted, InProgress, Completed}
    public QuestState questState = QuestState.NotStarted;
    [SerializeField]public TEAM tEAM;
    [SerializeField]public CombatResult combatResult;
    [SerializeField]public bool isCombatNPC;
    public String NPCID;

    private void Start()
    {
        dialogueUI = DialogueController.Instance;    
        NPCID ??= GlobalHelper.GenerateUniqueID(gameObject);
    }

    public bool CanInteract()
    {
        return !isDialogueActive;
    }

    public void Interact()
    {
        if(dialogueData == null || (PauseController.IsGamePaused && !isDialogueActive))
        return;
        if (isDialogueActive)
        {
            NextLine();
        }
        else
        {
            StartDialogue();
        }
        
    }

    void StartDialogue()
    {
        SyncQuestState();
        if(questState == QuestState.NotStarted)
        {
            dialogueIndex = 0;
        }
        else if(questState == QuestState.InProgress)
        {
            dialogueIndex = dialogueData.questInProgressIndex;
        }
        else if(questState == QuestState.Completed)
        {
            dialogueIndex = dialogueData.questCompleteIndex;
        }
        
        if(dialogueUI == null)
        {
            Debug.Log("DialogueUI não existe");
        }
        dialogueUI.SetNPCInfo(dialogueData.npcName, dialogueData.npcPortrait);
        dialogueUI.ShowDialogueUI(true);
        PauseController.SetPause(true);

        DisplayCurrentLine();
    }

    private void SyncQuestState()
    {
        if (isCombatNPC)
        {
            if(combatResult.jaVenceu == true)
            questState = QuestState.Completed;
            if(combatResult.jaBatalhou == true && combatResult.jaVenceu == false)
            questState = QuestState.InProgress;
        }
        if(dialogueData.quest == null) return;
        
        string questID = dialogueData.quest.questID;
        //Debug.Log(QuestController.Instance.IsQuestCompleted(questID));
        //Debug.Log(QuestController.Instance.isQuestHandedIn(questID));
        if (QuestController.Instance.IsQuestCompleted(questID) || QuestController.Instance.isQuestHandedIn(questID))
        {
            questState = QuestState.Completed;
            //Debug.Log("completa");
        }
        else if (QuestController.Instance.IsQuestActive(questID))
        {
            questState = QuestState.InProgress;
        }
    }
    void NextLine()
    {
        if (isTyping)
        {
            StopAllCoroutines();
            dialogueUI.setDialogueText(dialogueData.dialogueLines[dialogueIndex]);
            isTyping = false;
        }

        dialogueUI.ClearChoices();
        if(dialogueData.endDialogueLines.Length > dialogueIndex && dialogueData.endDialogueLines[dialogueIndex])
        {
            EndDialogue();
            return;
        }

        foreach(DialogueChoice dialogueChoice in dialogueData.choices)
        {
            Debug.Log(dialogueChoice.dialogueIndex);
            if(dialogueChoice.dialogueIndex == dialogueIndex)
            {
                DisplayChoices(dialogueChoice);
                return;
            }
        }
        if(++dialogueIndex < dialogueData.dialogueLines.Length)
        {
            DisplayCurrentLine();
        }
        else
        {
            EndDialogue();
        }
    }

    IEnumerator TypeLine()
    {
        isTyping = true;
        dialogueUI.setDialogueText("");
        foreach(char letter in dialogueData.dialogueLines[dialogueIndex])
        {
            dialogueUI.setDialogueText(dialogueUI.dialogueText.text += letter);
            SoundEffectManager.PlayVoice(dialogueData.voiceSound, dialogueData.voicePitch);
            yield return new WaitForSeconds(dialogueData.typingSpeed);
        }
        isTyping = false;
        if(dialogueData.autoProgressLines.Length > dialogueIndex && dialogueData.autoProgressLines[dialogueIndex])
        {
            yield return new WaitForSeconds(dialogueData.autoProgressDelay);
            NextLine();
        }
    }

    public void EndDialogue()
    {
        if(questState == QuestState.Completed && !QuestController.Instance.isQuestHandedIn(dialogueData.quest.questID))
        {
            HandleQuestCompletion(dialogueData.quest);
        }
        StopAllCoroutines();
        isDialogueActive = false;
        dialogueUI.setDialogueText("");
        dialogueUI.ShowDialogueUI(false);
        PauseController.SetPause(false);
    }

    void HandleQuestCompletion(Quest quest)
    {
        QuestController.Instance.HandInQuest(quest.questID);
        RewardController.Instance.GiveQuestReward(quest);
    }

    void DisplayChoices(DialogueChoice choice)
    {
        for(int i = 0; i < choice.choices.Length; i++)
        {
            int nextIndex = choice.nextDialogueIndexes[i];
            bool givesQuest = choice.givesQuest[i];
            bool startBattle = choice.startCombat[i];
            dialogueUI.CreateChoiceButton(choice.choices[i], () => ChooseOption(nextIndex, givesQuest,startBattle));
        }
    }
    
    void ChooseOption(int nextIndex, bool givesQuest, bool startBattle)
    {
        if (givesQuest)
        {
            QuestController.Instance.AcceptQuest(dialogueData.quest);
            questState = QuestState.InProgress;
            Debug.Log(questState);
        }
        if (startBattle)
        {
            combatResult.jaBatalhou = true;
           // SaveController.Instance.SaveGame();
            DataManager.Instance.nPC = this;
            SceneController.ChangeScene(SceneName);
        }
        dialogueIndex = nextIndex;
        dialogueUI.ClearChoices();
        DisplayCurrentLine();
    }
    void DisplayCurrentLine()
    {
        StopAllCoroutines();
        StartCoroutine(TypeLine());
    }
}
