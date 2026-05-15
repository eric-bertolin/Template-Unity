using System;
using System.Collections.Generic;
using System.Threading;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UI;


public class PieceManager : MonoBehaviour
{
    [HideInInspector]
    public bool mIsKingAlive = true;

    public GameObject mPiecePrefab;

    public List<BasePiece> mWhitePieces = null;
    public List<BasePiece> mBlackPieces = null;
    private List<BasePiece> mPromotedPieces = new List<BasePiece>();
    [SerializeField] public String SceneName;

    public bool isBlackTurn;
    public int TurnCount = 0;

    
    private Dictionary<string, Type> mPieceLibrary = new Dictionary<string, Type>()
    {
        {"P",  typeof(Pawn)},
        {"R",  typeof(Rook)},
        {"KN", typeof(Knight)},
        {"B",  typeof(Bishop)},
        {"K",  typeof(King)},
        {"Q",  typeof(Queen)},
        {"Art", typeof(Artificer)},
        {"Barb", typeof(Barbarian)},
        {"Bard", typeof(Bard)},
        {"Cle", typeof(Cleric)},
        {"Druid", typeof(Druid)},
        {"Mage", typeof(Mage)},
        {"Monk", typeof(Monk)},
        {"Pal", typeof(Paladin)},
        {"Ranger", typeof(Ranger)},
        {"Rogue",typeof(Rogue)},
        {"Warlock", typeof(Warlock)},
        {"Warrior", typeof(Warrior)},
        {"Wiz", typeof(Wizard)}
    };
    
    public void Setup(Board board)
    {
        // Create white pieces
        mWhitePieces = CriaPecas();
        // Create place pieces
        mBlackPieces = CriaPecasOponente();

        // Place pieces
        ColocaPeca(board,mWhitePieces);
        ColocaPeca(board,mBlackPieces);

        // White goes first
        SwitchSides(Color.black);
    }
    
    public BasePiece CreatePiece(Type pieceType)
    {
        // Create new object
        GameObject newPieceObject = Instantiate(mPiecePrefab);
        newPieceObject.transform.SetParent(transform);

        // Set scale and position
        newPieceObject.transform.localScale = new Vector3(1, 1, 1);
        newPieceObject.transform.localRotation = Quaternion.identity;

        // Store new piece
        BasePiece newPiece = (BasePiece)newPieceObject.AddComponent(pieceType);

        return newPiece;
    }
    //eu sei que essas duas funções poderiam ser uma só 
    private List<BasePiece> CriaPecas()
    {
        
        List<BasePiece> newPieces = new List<BasePiece>();
        TEAM Pteam = DataManager.Instance.PlayerTeam;
        for (int i = 0; i < Pteam.piecesNames.Length; i++)
        {
            // Get the type
            string key = Pteam.piecesNames[i];
            Type pieceType = mPieceLibrary[key];
            Vector2Int position = Pteam.Positions[i];
            // Create
            BasePiece newPiece = CriaPeca(pieceType,position.x,position.y);
            newPiece.level = Pteam.levels[i];
            newPieces.Add(newPiece);

            // Setup
            newPiece.Setup(Color.white, Color.white, this);
        }

        return newPieces;
    }

    private List<BasePiece> CriaPecasOponente()
    {
        List<BasePiece> newPieces = new List<BasePiece>();
        TEAM npcTeam = DataManager.Instance.nPC.tEAM;
        for (int i = 0; i < npcTeam.piecesNames.Length; i++)
        {
            // Get the type
            string key = npcTeam.piecesNames[i];
            Type pieceType = mPieceLibrary[key];
            Vector2Int position = npcTeam.Positions[i];
            // Create
            BasePiece newPiece = CriaPeca(pieceType,position.x,position.y);
            newPiece.level = npcTeam.levels[i];
            newPieces.Add(newPiece);

            // Setup
            newPiece.Setup(Color.black, Color.black, this);
        }

        return newPieces;
    }
    public BasePiece CriaPeca(Type pieceType, int x, int y)
    {
        // Create new object
        GameObject newPieceObject = Instantiate(mPiecePrefab);
        newPieceObject.transform.SetParent(transform);

        // Set scale and position
        newPieceObject.transform.localScale = new Vector3(1, 1, 1);
        newPieceObject.transform.localRotation = Quaternion.identity;
        // Store new piece
        BasePiece newPiece = (BasePiece)newPieceObject.AddComponent(pieceType);
        newPiece.localInicial.x = x;
        newPiece.localInicial.y = y;
        return newPiece;
    }

    private void ColocaPeca(Board board, List<BasePiece> pieces)
    {
        for(int i = 0; i<pieces.Count; i++)
        {
            pieces[i].Place(board.mAllCells[pieces[i].localInicial.x, pieces[i].localInicial.y]);
        }
    }
    private void SetInteractive(List<BasePiece> allPieces, bool value)
    {
        foreach (BasePiece piece in allPieces)
            piece.enabled = value;
    }


    public void SwitchSides(Color color)
    {
        if (!mIsKingAlive)
        {
            if(!isBlackTurn)
            DataManager.Instance.nPC.combatResult.jaVenceu = true;
            SceneController.ChangeScene(SceneName);
            //SaveController.Instance.LoadGame();
            // Reset pieces
            //ResetPieces();

            // King has risen from the dead
            //mIsKingAlive = true;

            // Change color to black, so white can go first again
            //color = Color.black;
            //TurnCount = 0;
        }
        else
        {isBlackTurn = color == Color.white ? true : false;

        // Set team interactivity
        SetInteractive(mWhitePieces, !isBlackTurn);

        // Disable this so player can't move pieces
        //SetInteractive(mBlackPieces, isBlackTurn);
        
        // Set promoted interactivity
        foreach (BasePiece piece in mPromotedPieces)
        {
            bool isBlackPiece = piece.mColor != Color.white ? true : false;
            bool isPartOfTeam = isBlackPiece == true ? isBlackTurn : !isBlackTurn;

            piece.enabled = isPartOfTeam;
        }
        
        if (isBlackTurn)
            ChoosePieceToMove();
        
        TurnCount++;}
    }

    public void ResetPieces()
    {
        foreach (BasePiece piece in mPromotedPieces)
        {
            piece.Kill();
            Destroy(piece.gameObject);
        }

        mPromotedPieces.Clear();

        foreach (BasePiece piece in mWhitePieces)
            piece.Reset();

        foreach (BasePiece piece in mBlackPieces)
            piece.Reset();
    }

    public void PromotePiece(Pawn pawn, Cell cell, Color teamColor, Color spriteColor)
    {
        // Kill Pawn
        pawn.Kill();

        // Create
        
        BasePiece promotedPiece = CreatePiece(typeof(Queen));
        promotedPiece.Setup(teamColor, spriteColor, this);

        // Place piece
        promotedPiece.Place(cell);

        // Add
        mPromotedPieces.Add(promotedPiece);
    }
    //não lembro pq fiz duas funções quase idênticas mas pelo visto isso faz
    public void PromoteRogue(Pawn pawn, Cell cell, Color teamColor, Color spriteColor)
    {
        // Kill Pawn
        pawn.Kill();

        // Create
        
        BasePiece promotedPiece = CreatePiece(typeof(RogueQ));
        promotedPiece.Setup(teamColor, spriteColor, this);

        // Place piece
        promotedPiece.Place(cell);

        // Add
        mPromotedPieces.Add(promotedPiece);
    }
    public void ButtonSwitchSides()
    {
        if(!isBlackTurn)
        SwitchSides(Color.white);
    }
#region utils
    public BasePiece RetornaRei()
    {
        for(int i = 0; i < mBlackPieces.Count; i++)
        {
            BasePiece piece = mBlackPieces[i];
            if(piece.GetType() == typeof(King))
            {
                return piece;
            }
        }
        return null;
    }
    
    public BasePiece NextPiece()
    {
        foreach(BasePiece piece in mBlackPieces)
        {
            Type type = piece.GetType();
            if(type == typeof(Queen))
            {
                return piece;
            }
            if(type == typeof(Pawn))
            {
                return piece;
            }
            if(type == typeof(Rook))
            {
                return piece;
            }
            if(type == typeof(Bishop))
            {
                return piece;
            }
            if(type == typeof(Knight))
            {
                return piece;
            }
        }
        return MoveRandomPiece();
    }
    
#endregion
#region IAMOVE
    public void ChoosePieceToMove()
    {
        if(mBlackPieces.Count == 1)
        {
            BasePiece piece = RetornaRei();
            if(piece.HasMove())
            {
                Debug.Log("0PM");
                piece.BlackPieceMove(0);
                return;
            }
        }
        else
        {
            BasePiece Rei = RetornaRei();
            if (Rei.HasPieceInHighLightedCells() && Rei.HasMove())
            {
                Debug.Log("0.1PM");
                Rei.BlackPieceMove(0);
                return;
            }
            else
            {
                BasePiece piece = NextPiece();

                if (piece.isKingInHighLightedCells())
                    {
                        //Debug.Log("1PM");
                        piece.BlackPieceMove(1);
                        return;
                    }
                if (piece.HasPieceInHighLightedCells())
                    {
                        //Debug.Log("2PM");
                        piece.BlackPieceMove(2);
                        return;   
                    }
                else
                    {
                        //Debug.Log("3PM");
                        piece = MoveRandomPiece();
                    if (piece.IsSkillPossible)
                    {
                        piece.Skill();
                        piece.IsSkillPossible = false;
                        piece.ListaFunc();
                        return;
                    }
                        piece.BlackPieceMove(3);
                        return;
                    }

            }
        }
        //Debug.Log("4PM");
        BasePiece FinalPiece = MoveRandomPiece();
        FinalPiece.BlackPieceMove(4);
    }

    private BasePiece MoveRandomPiece()
    {
        BasePiece finalPiece = null;

        while (!finalPiece)
        {
            // Get piece
            int i = UnityEngine.Random.Range(0, mBlackPieces.Count);
            BasePiece newPiece = mBlackPieces[i];

            // Does this piece have any moves?
            if (!newPiece.HasMove())
                continue;

            // Is piece active?
            if (newPiece.gameObject.activeInHierarchy)
                finalPiece = newPiece;
        }

        return finalPiece;
    }


#endregion
}