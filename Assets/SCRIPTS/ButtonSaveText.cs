using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class ButtonSaveText : MonoBehaviour
{
    [SerializeField] private TMP_Text GameSavedText;
    public float duration ;
    float timer;
    bool running = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameSavedText.enabled = false;
    }

    void Update()
    {
        if(running)
        {
        timer += Time.deltaTime;
        if(timer > duration)
        {
            SetTextFalse();
            timer = 0;
            running = false;
        }
        }
    }
    public void SetTextTrue()
    {
        GameSavedText.enabled = true;
        running = true;
    }
    public void SetTextFalse()
    {
        GameSavedText.enabled = false;
    }
}
