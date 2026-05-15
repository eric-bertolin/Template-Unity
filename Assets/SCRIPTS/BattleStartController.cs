using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class BattleStartController : MonoBehaviour
{
    public static BattleStartController Instance;


    private void Awake()
    {
        if(Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void Start()
    {
        PauseController.SetPause(true);
    }

}
