using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public Board mBoard;
    public PieceManager mPieceManager;
    public static GameManager CombatInstanceManager{get;set;}
    void Awake()
    {
        if (CombatInstanceManager ==  null) CombatInstanceManager = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Create the board
        mBoard.Create();

        // Create pieces
        mPieceManager.Setup(mBoard);
    }
}