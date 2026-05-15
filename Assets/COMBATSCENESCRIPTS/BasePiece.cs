using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using TMPro;
using System;
using UnityEditor.SceneManagement;
using Unity.Collections;
using System.Data.Common;
using NUnit.Framework;
using System.Linq;

public abstract class BasePiece : EventTrigger
{
    [HideInInspector]
    public Color mColor = Color.clear;
    public bool mIsFirstMove = true;

    protected Cell mOriginalCell = null;
    protected Cell mCurrentCell = null;
    protected Cell cellB = null;
    protected RectTransform mRectTransform = null;
    protected PieceManager mPieceManager;

    protected Cell mTargetCell = null;

    protected Vector3Int mMovement = Vector3Int.one;
    protected List<Cell> mHighlightedCells = new List<Cell>();
    public Vector2Int localInicial;

    public bool IsSkillPossible = false;
    public Sprite UIimage;
    public TextMeshProUGUI UITExt;
    public float Health;
    public float Damage;
    public float Defense;
    public float Speed;
    public bool Fireball;
    public float level = 1;
     private Dictionary<int, Type> PrioridadeDeClasse = new Dictionary<int, Type>()
    {
        {1, typeof(Bard)},
        {2, typeof(Cleric)},
        {3, typeof(Druid)},
        {4,typeof(Rogue)},
        {5, typeof(Paladin)},
        {6, typeof(Mage)},
        {7, typeof(Artificer)},
        {8, typeof(Warrior)},
        {9, typeof(Wizard)},
        {10, typeof(Monk)},
        {11, typeof(Barbarian)},                        
        {12, typeof(Ranger)},        
        {13, typeof(Warlock)}     
    };
    
    public virtual void Setup(Color newTeamColor, Color32 newSpriteColor, PieceManager newPieceManager)
    {
        mPieceManager = newPieceManager;
        float levelMult = (level/100) + 1;
        this.Health = 0.1f * levelMult ;
        this.Damage = 0.1f * levelMult;
        this.Defense = 0.1f * levelMult;
        this.Speed = 0.1f * levelMult;
        this.enabled = false;
        mColor = newTeamColor;
       // GetComponent<Image>().color = newSpriteColor;
        mRectTransform = GetComponent<RectTransform>();
    }

    public virtual void Place(Cell newCell)
    {
        // Cell stuff
        mCurrentCell = newCell;
        mOriginalCell = newCell;
        mCurrentCell.mCurrentPiece = this;

        // Object stuff
        transform.position = newCell.transform.position;
        gameObject.SetActive(true);
    }

    public void Reset()
    {
        Kill();

        mIsFirstMove = true;

        Place(mOriginalCell);
    }

    public virtual void Kill()
    {
        // Clear current cell
        mCurrentCell.mCurrentPiece = null;

        // Remove piece
        gameObject.SetActive(false);
    }

    public bool HasMove()
    {
        CheckPathing();

        // If no moves
        if (mHighlightedCells.Count == 0)
            return false;

        // If moves available
        return true;
    }

    public void ComputerMove()
    {
        //Get random cell
         int i = UnityEngine.Random.Range(0, mHighlightedCells.Count);
         mTargetCell = mHighlightedCells[i];

        // Move to new cell
        // Move();

        //  End turn
        //mPieceManager.SwitchSides(mColor);
    }

    #region Movement
    private void CreateCellPath(int xDirection, int yDirection, int movement)
    {
        // Target position
        int currentX = mCurrentCell.mBoardPosition.x;
        int currentY = mCurrentCell.mBoardPosition.y;

        // Check each cell
        for (int i = 1; i <= movement; i++)
        {
            currentX += xDirection;
            currentY += yDirection;

            // Get the state of the target cell
            CellState cellState = CellState.None;
            cellState = mCurrentCell.mBoard.ValidateCell(currentX, currentY, this);

            // If enemy, add to list, break
            if (cellState == CellState.Enemy)
            {
                mHighlightedCells.Add(mCurrentCell.mBoard.mAllCells[currentX, currentY]);
                break;
            }

            // If the cell is not free, break
            if (cellState != CellState.Free)
                break;

            // Add to list
            mHighlightedCells.Add(mCurrentCell.mBoard.mAllCells[currentX, currentY]);
        }
    }
    protected virtual void CheckPathing()
    {
        // Horizontal
        CreateCellPath(1, 0, mMovement.x);
        CreateCellPath(-1, 0, mMovement.x);

        // Vertical 
        CreateCellPath(0, 1, mMovement.y);
        CreateCellPath(0, -1, mMovement.y);

        // Upper diagonal
        CreateCellPath(1, 1, mMovement.z);
        CreateCellPath(-1, 1, mMovement.z);

        // Lower diagonal
        CreateCellPath(-1, -1, mMovement.z);
        CreateCellPath(1, -1, mMovement.z);
    }

    protected void ShowCells()
    {
        foreach (Cell cell in mHighlightedCells)
            cell.mOutlineImage.enabled = true;
    }

    protected void ClearCells()
    {
        foreach (Cell cell in mHighlightedCells)
            cell.mOutlineImage.enabled = false;

        mHighlightedCells.Clear();
    }

    protected virtual void Move()
    {
        // First move switch
        mIsFirstMove = false;
        BasePiece Defender = mTargetCell.mCurrentPiece;
        if (Defender != null)
        {
            Defender.Health = AttackDamage(this, Defender);
            mCurrentCell.mCurrentPiece = this;
            voltaProLugar();
            mCurrentCell = cellB;
            transform.position = mCurrentCell.transform.position;
            Debug.Log(Defender.Health);
            if(Defender.Health <= 0)
            {
                // If there is an enemy piece, remove it
                mTargetCell.RemovePiece();

                // Clear current
                mCurrentCell.mCurrentPiece = null;

                // Switch cells
                mCurrentCell = mTargetCell;
                mCurrentCell.mCurrentPiece = this;

                // Move on board
                transform.position = mCurrentCell.transform.position;
                mTargetCell = null;
            }
        }if(Defender == null)
        {
        // Clear current
        mCurrentCell.mCurrentPiece = null;
        // Switch cells
        mCurrentCell = mTargetCell;
        mCurrentCell.mCurrentPiece = this;

        // Move on board
        transform.position = mCurrentCell.transform.position;
        mTargetCell = null;
        }
    }
    #endregion

    #region Events
    public override void OnBeginDrag(PointerEventData eventData)
    {
        base.OnBeginDrag(eventData);

        // Test for cells
        CheckPathing();

        // Show valid cells
        ShowCells();
    }

    public override void OnDrag(PointerEventData eventData)
    {
        base.OnDrag(eventData);

        // Follow pointer
        transform.position += (Vector3)eventData.delta;

        // Check for overlapping available squares
        foreach (Cell cell in mHighlightedCells)
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(cell.mRectTransform, Input.mousePosition))
            {
                // If the mouse is within a valid cell, get it, and break.
                    mTargetCell = cell;
                    break;

            }

            // If the mouse is not within any highlighted cell, we don't have a valid move.
            mTargetCell = null;
        }
    }

    public override void OnEndDrag(PointerEventData eventData)
    {
        base.OnEndDrag(eventData);

        // Hide
        ClearCells();

        // Return to original position
        if (!mTargetCell)
        {
            transform.position = mCurrentCell.gameObject.transform.position;
            return;
        }

        // Move to new cell
        Move();

        // End turn
        mPieceManager.SwitchSides(mColor);
    }
    #endregion

    #region Combate
    public virtual float AttackDamage(BasePiece attacker, BasePiece Defender)
    {
        float Dano = Esquiva(attacker,Defender) - Deffend(attacker, Defender);
        if(Dano<=0)
        Dano = 0.1f;
        if(Defender.GetType() == typeof(Barbarian) && Defender.Health <= 1)
        {
            Defender.fury();
            Debug.Log(Defender.Damage);
        }
        else if(Defender.GetType() == typeof(King) && ConfereTipo(Defender,typeof(Bard)) && Defender.Health == 0)
        {
            Defender.Health += Defender.Health/2;
        }
        else if(attacker.GetType() == typeof(RogueQ) && CanKillInsta(attacker, Defender))
        {
            Defender.Kill();
            Debug.Log("Insta");
        }
        else if(Defender.GetType() == typeof(Monk))
        {
            attacker.Health = AttackDamage(Defender,attacker);
        }
        else if(attacker.GetType() == typeof(Paladin))
        {
            BasePiece Rei = ReiCorrespondente(attacker);
            Rei.Health += attacker.Damage/2;
        }
        return Defender.Health - Dano;
    }

    public virtual float Deffend(BasePiece attacker, BasePiece Defender)
    {
        float D = attacker.Damage - Defender.Defense;
        if(D < 0)
        D = 0;
        return D;
    }

    public virtual float Esquiva(BasePiece attacker, BasePiece Defender)
    {
        if(attacker.Speed > Defender.Speed * 5)
        {
            return attacker.Damage * 2;
        }
        if(attacker.Speed < Defender.Speed / 4)
        {
            return 0;
        }
        else
        {
            return attacker.Damage;
        }
    }
    #endregion

    #region Utils
    public virtual void Skill()
    {
        Debug.Log("Skill usada:" + GetType());
        mPieceManager.SwitchSides(Color.white);
    }

    public void voltaProLugar()
    {
        int Tx = mTargetCell.mBoardPosition.x;
        int Ty = mTargetCell.mBoardPosition.y;
        int Cx = mCurrentCell.mBoardPosition.x;
        int Cy = mCurrentCell.mBoardPosition.y;
        if(Tx > Cx && Ty == Cy)
        {
            //x-1
            cellB = mCurrentCell.mBoard.mAllCells[Tx-1,Ty];
        }
        if(Tx < Cx && Ty == Cy)
        {
            //x+1
            cellB = mCurrentCell.mBoard.mAllCells[Tx+1,Ty];
        }
        if(Tx == Cx && Ty > Cy)
        {
            //y-1
            cellB = mCurrentCell.mBoard.mAllCells[Tx,Ty-1];
        }
        if(Tx == Cx && Ty < Cy)
        {
            //y+1
            cellB = mCurrentCell.mBoard.mAllCells[Tx,Ty+1];
        }
        if(Tx > Cx && Ty > Cy)
        {
            //x e y -1
            cellB = mCurrentCell.mBoard.mAllCells[Tx-1,Ty-1];
        }
        if(Tx > Cx && Ty < Cy)
        {
           //x-1 y+1
           cellB = mCurrentCell.mBoard.mAllCells[Tx-1,Ty+1];
        }
        if(Tx < Cx && Ty < Cy)
        {
            //x e y + 1
            cellB = mCurrentCell.mBoard.mAllCells[Tx+1,Ty+1];
        }
        if(Tx < Cx && Ty > Cy)
        {
            //x+1 y-1
            cellB = mCurrentCell.mBoard.mAllCells[Tx+1,Ty-1];
        }
    }

    public void fury()
    {
        this.Damage += 3;
        this.Speed += 2;
        this.Defense += 3;
    }

    public bool ConfereTipo(BasePiece a, Type tipo)
    {
        List<BasePiece> pieces = GetLista(a,false);
        for(int i = 0; i<pieces.Count; i++)
        {
            if(pieces.GetType() == tipo)
            return true;
        }
        return false;
    }

    public List<BasePiece> GetLista(BasePiece piece, bool contrario)
    {
        if(piece.mColor == Color.white && !contrario)
        {
            return piece.mPieceManager.mWhitePieces;
        }
        if(piece.mColor == Color.black && !contrario)
        {
            return piece.mPieceManager.mBlackPieces;
        }
        if(piece.mColor == Color.white && contrario)
        {
            return piece.mPieceManager.mBlackPieces;
        }
        if(piece.mColor == Color.black && contrario)
        {
            return piece.mPieceManager.mWhitePieces;
        }
        return null;
    }
    public bool CanKillInsta(BasePiece Attacker, BasePiece Defender)
    {
        Type type = Defender.GetType();
        int yA = Attacker.mCurrentCell.mBoardPosition.y;
        int yD = Defender.mCurrentCell.mBoardPosition.y;
        if(type == typeof(Queen) || type == typeof(King))
        return false;
        else
        {
            if(yA == yD + 1)
            return true;
        }
        Debug.Log(yA);
        Debug.Log(yD);
        return false;
    }

    public BasePiece ReiCorrespondente(BasePiece piece)
    {
        List<BasePiece> list = GetLista(piece,false);
        for(int i = 0; i < list.Count; i++)
        {
            if(list[i].GetType() == typeof(King))
            return list[i];
        }
        return null;
    }
    public Vector2Int MelhorPosicao()
    {
        Cell cellRei = CelulaDoReiBranco();
        int CRx = cellRei.mBoardPosition.x;
        int CRy = cellRei.mBoardPosition.y;
        int Tx = mCurrentCell.mBoardPosition.x;
        int Ty = mCurrentCell.mBoardPosition.y;
        int Dx = Math.Abs(Tx - CRx);
        int Dy = Math.Abs(Ty - CRy);
        Vector2Int PMP = new Vector2Int();
        Vector2Int MenorDist = new Vector2Int();
        foreach(Cell cell in mHighlightedCells)
        {
            int Bx = cell.mBoardPosition.x;
            int By = cell.mBoardPosition.y;
            int BDx = Math.Abs(Bx - CRx);
            int BDy = Math.Abs(By - CRy);
            if(BDx == 1 && BDy == 1)
            {
                PMP.x = Bx;
                PMP.y = By;
                break;
            }
            if(BDx < Dx && BDy < Dy)
            {
                Dx = BDx;
                Dy = BDy;
                PMP.x = Bx;
                PMP.y = By;
            }
            else if(BDx < Dx || BDy < Dy)
            {
                Dx = BDx;
                Dy = BDy;
                PMP.x = Bx;
                PMP.y = By;
            }
        }
        MenorDist.x = Dx;
        MenorDist.y = Dy;
        return MenorDist;
    }
    public Vector2Int RetornaPosicao()
    {
        return mCurrentCell.mBoardPosition;
    }
    public bool CelulaValida(Cell cell)
    {
        int currentX = cell.mBoardPosition.x;
        int currentY = cell.mBoardPosition.y;
        CellState cellState = CellState.None;
        cellState = mCurrentCell.mBoard.ValidateCell(currentX, currentY, this);
        if(cellState == CellState.Free)
        return true;
        return false;
    }
    public void MovimentoIA(Cell cell)
    {
        Debug.Log("1");
        if (CelulaValida(cell))
        {
            mTargetCell = cell;
        }
        else
        {
            ComputerMove();
        }
    }

    public bool isInDiagonal(int x, int y, int Ox, int Oy)
    {
        if( x != Ox && y != Oy)
        return true;
        return false;
    }
    public void PraOndeFugirRei()
    {
        int x = mCurrentCell.mBoardPosition.x;
        int y = mCurrentCell.mBoardPosition.y;
        //List<Vector2> vectors = new List<Vector2>();
        List<BasePiece> pieces = new List<BasePiece>();
        foreach(Cell cell in mHighlightedCells)
        {
            if(cell.mCurrentPiece != null)
            {
                //vectors.Add(cell.mBoardPosition);
                pieces.Add(cell.mCurrentPiece);
            }
        }
        for(int i = 0; i < pieces.Count; i++)
        {
            int Ox = pieces[i].mCurrentCell.mBoardPosition.x;
            int Oy = pieces[i].mCurrentCell.mBoardPosition.y;
            bool Diagonal = isInDiagonal(x,y,Ox,Oy);
            if(pieces[i].GetType() == typeof(Rook))
            {
                if (Diagonal)
                mTargetCell = pieces[i].mCurrentCell;
                else
                {
                    if(Ox == x)
                    {
                        MovimentoIA(mCurrentCell.mBoard.mAllCells[x+1,y]);
                    }
                    if(Oy == y)
                    {
                        MovimentoIA(mCurrentCell.mBoard.mAllCells[x,y+1]);
                    }
                }
            }
            if(pieces[i].GetType() == typeof(Bishop))
            {
                if (Diagonal)
                {
                    if(CelulaValida(mCurrentCell.mBoard.mAllCells[x+1,y]))
                    mTargetCell = mCurrentCell.mBoard.mAllCells[x+1,y];
                    else if(CelulaValida(mCurrentCell.mBoard.mAllCells[x-1,y]))
                    mTargetCell = mCurrentCell.mBoard.mAllCells[x-1,y];
                    else if(CelulaValida(mCurrentCell.mBoard.mAllCells[x,y+1]))
                    mTargetCell = mCurrentCell.mBoard.mAllCells[x,y+1];
                    else if(CelulaValida(mCurrentCell.mBoard.mAllCells[x,y-1]))
                    mTargetCell = mCurrentCell.mBoard.mAllCells[x,y-1];
                    else
                    ComputerMove();
                }
                else
                {
                    mTargetCell = pieces[i].mCurrentCell;
                }
            }
            if(pieces[i].GetType()== typeof(Pawn))
            {
                if(Diagonal && Oy<y)
                MovimentoIA(mCurrentCell.mBoard.mAllCells[x,y-1]);
                else
                MovimentoIA(pieces[i].mCurrentCell);          
            }
            if(pieces[i].GetType() == typeof(Knight))
            {
                if(Diagonal)
            {   
                if(CelulaValida(mCurrentCell.mBoard.mAllCells[x+1,y]))
                mTargetCell = mCurrentCell.mBoard.mAllCells[x+1,y];
                else if(CelulaValida(mCurrentCell.mBoard.mAllCells[x-1,y]))
                mTargetCell = mCurrentCell.mBoard.mAllCells[x-1,y];
            }
                else
                mTargetCell = pieces[i].mCurrentCell;
            }
            if(pieces[i].GetType() == typeof(Queen))
            {
                ComputerMove();
            }
            if(pieces[i].GetType() == typeof(King))
            {
                mTargetCell = pieces[i].mCurrentCell;
            }
        }
        if(mTargetCell == null)
        ComputerMove();
    }

    public Cell CelulaDoReiBranco()
    {
        foreach(BasePiece piece in mPieceManager.mWhitePieces)
        {
            if(piece.GetType() == typeof(King))
            return piece.mCurrentCell;
        }
        return null;
    }

    public bool isKingInHighLightedCells()
    {
        Cell cell = CelulaDoReiBranco();
        foreach(Cell c in mHighlightedCells)
        {
            if(c == cell)
            {
                return true;
            }
        }
        return false;
    }

    public bool HasPieceInHighLightedCells()
    {
        foreach(Cell cell in mHighlightedCells)
        {
            if(cell.mCurrentPiece != null && cell.mCurrentPiece.mColor != mColor)
            {Debug.Log(cell.mCurrentPiece);return true;}
        }
        return false;
    }

    public void AnyPieceInHighLighedCells()
    {
        List<BasePiece> pieces = new List<BasePiece>();
        int key = 0;
        foreach(Cell cell in mHighlightedCells)
        {
            if(cell.mCurrentPiece != null)
            {
                pieces.Add(cell.mCurrentPiece);
            }
        }
        if(pieces.Count == 1)
        {mTargetCell = pieces[0].mCurrentCell;return;}
        //Isso é uma fila de preferência para atacar
        else
        {
            foreach(BasePiece piece in pieces)
            {
                Type tipo = piece.GetType();
                if (PrioridadeDeClasse.ContainsValue(tipo))
                {
                    int Bufferkey = PrioridadeDeClasse.FirstOrDefault(x => x.Value == tipo).Key;
                    if(Bufferkey > key)
                    key = Bufferkey;
                }
                else
                {mTargetCell = piece.mCurrentCell;return;}
            }
        }
        foreach(BasePiece piece1 in pieces)
        {
            Type tipo = piece1.GetType();
            if(tipo == PrioridadeDeClasse[key])
            {
                mTargetCell = piece1.mCurrentCell;
                return;
            }
        }
    }

    public void irEmDirecaoAoRei()
    {
        Cell cellRei = CelulaDoReiBranco();
        int CRx = cellRei.mBoardPosition.x;
        int CRy = cellRei.mBoardPosition.y;
        int Tx = mCurrentCell.mBoardPosition.x;
        int Ty = mCurrentCell.mBoardPosition.y;
        int Dx = Math.Abs(Tx - CRx);
        int Dy = Math.Abs(Ty - CRy);
        Vector2Int PMP = new Vector2Int();
        foreach(Cell cell in mHighlightedCells)
        {
            int Bx = cell.mBoardPosition.x;
            int By = cell.mBoardPosition.y;
            int BDx = Math.Abs(Bx - CRx);
            int BDy = Math.Abs(By - CRy);
            if(BDx == 1 && BDy == 1)
            {
                PMP.x = Bx;
                PMP.y = By;
                break;
            }
            if(BDx < Dx && BDy < Dy)
            {
                Dx = BDx;
                Dy = BDy;
                PMP.x = Bx;
                PMP.y = By;
            }
            else if(BDx < Dx || BDy < Dy)
            {
                Dx = BDx;
                Dy = BDy;
                PMP.x = Bx;
                PMP.y = By;
            }
        }
        Debug.Log(GetType());
        Debug.Log(PMP.x + "\n" + PMP.y);
        mTargetCell = mCurrentCell.mBoard.mAllCells[PMP.x,PMP.y];
    }

    public void ListaFunc()
    {
        Move();
        ClearCells();
        mPieceManager.SwitchSides(mColor);
    }

#endregion
#region IA
    public void BlackPieceMove(int Caso)
    {
        //Movimento da "IA"
        // - detectar se o rei está em perigo e se deve se afastar
        if(Caso == 0)
        {
            Debug.Log("0BP");
            PraOndeFugirRei();
            ListaFunc();
            return;
        }
        // Caso 1 - Rei pode ser atacado diretamente
        if (Caso == 1)
        {
            Debug.Log("1BP");            
            mTargetCell = CelulaDoReiBranco();
            ListaFunc();
            return;
        }
        // Caso 2 - Atacar Qualquer peça que puder seguindo uma prioridade
        if(Caso == 2)
        {
            Debug.Log("2BP");
            AnyPieceInHighLighedCells();
            ListaFunc();
            return;
        }
        // Caso 3 - Ir em direção ao rei
        if(Caso == 3)
        {   
            Debug.Log("3BP");
            if(GetType() == typeof(Pawn))
            {
                ComputerMove();
            }
            irEmDirecaoAoRei();
            ListaFunc();
            return;
        }
        if(Caso == 4)
        {
            Debug.Log("4BP");
            ComputerMove();
            ListaFunc();
            return;
        }
    }
}
#endregion