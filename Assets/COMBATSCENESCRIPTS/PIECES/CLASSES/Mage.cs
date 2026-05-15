using System.Linq;
using UnityEngine;

public class Mage : Pawn
{
    public override void Setup(Color newTeamColor, Color32 newSpriteColor, PieceManager newPieceManager)
    {
        // Base setup
        base.Setup(newTeamColor, newSpriteColor, newPieceManager);
        this.Health += 0;
        this.Damage += 4;
        this.Speed += 0;
        this.Defense += 0;
        this.IsSkillPossible = true;
    }

    public override void Skill()
    {
        Fireball = true;
        for(int i = 0; i < mCurrentCell.mBoard.numColunasX; i++){
            for(int j = 0; j< mCurrentCell.mBoard.numFileirasY; j++)
            {
                CellState cellState = CellState.None;
                cellState = mCurrentCell.mBoard.ValidateCell(i, j, this);
                if(cellState != CellState.OutOfBounds)
                mHighlightedCells.Add(mCurrentCell.mBoard.mAllCells[i,j]);
            }
        }
        ShowCells();

    }

    public void Update()
    {   
        if(Fireball == true)
        {
        if (Input.GetMouseButtonDown(0))
        {
        foreach (Cell cell in mHighlightedCells.ToList())
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(cell.mRectTransform, Input.mousePosition))
            {
                // If the mouse is within a valid cell, get it, and break.
                    mTargetCell = cell;
                    Debug.Log(mTargetCell.mBoardPosition);
                    ClearCells();
                    fireBallArea();
                    Fireball = false;
                    break;
            }

            // If the mouse is not within any highlighted cell, we don't have a valid move.
            mTargetCell = null;
            ClearCells();
        }
        }}
    }

    public void fireBallDamage(Cell cell)
    {
        CellState cellState = CellState.None;
        cellState = cell.mBoard.ValidateCell(cell.mBoardPosition.x, cell.mBoardPosition.y, this);
        if(cellState == CellState.Enemy || cellState == CellState.Friendly)
        {
            if(cell.mCurrentPiece.GetType() != typeof(King))
            cell.mCurrentPiece.Health -= 4;
            if(cell.mCurrentPiece.Health <= 0)
            {
                cell.mCurrentPiece.Kill();
            }
        }
    }

    public void fireBallArea()
    {
        int x = mTargetCell.mBoardPosition.x;
        int y = mTargetCell.mBoardPosition.y;
        ValidateFireball(x,y);
        ValidateFireball(x+1,y);
        ValidateFireball(x,y+1);
        ValidateFireball(x+1,y+1);
        ValidateFireball(x-1,y);
        ValidateFireball(x,y-1);
        ValidateFireball(x-1,y-1);
        ValidateFireball(x+1,y-1);
        ValidateFireball(x-1,y+1);
    }

    public void ValidateFireball(int x, int y)
    {
        CellState cellState = CellState.None;
        cellState = mCurrentCell.mBoard.ValidateCell(x, y, this);
        if(cellState != CellState.OutOfBounds && cellState != CellState.None)
        {
            fireBallDamage(mCurrentCell.mBoard.mAllCells[x,y]);
        }
    }
}
