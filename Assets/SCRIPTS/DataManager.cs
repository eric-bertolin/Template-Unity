using UnityEngine;

public class DataManager : MonoBehaviour
{
    public NPC nPC;
    [SerializeField]public TEAM PlayerTeam;
    public static DataManager Instance;
    public bool ganhou{get;set;}
    public bool HadFight{get;set;}
    private void Awake()
    {
        if(Instance == null) Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
