using UnityEngine;

public class PlayerTeam : MonoBehaviour
{
    public static PlayerTeam Instance{get;set;}
    [SerializeField] public TEAM playerTeam;
    void Awake()
    {
        if (Instance ==  null) Instance = this;
        else Destroy(gameObject);
    }
}
