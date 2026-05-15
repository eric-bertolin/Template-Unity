using Unity.VisualScripting;
using UnityEngine;

public class Warrior : Knight
{
    public bool CanGetBuff = true;
    public override void Setup(Color newTeamColor, Color32 newSpriteColor, PieceManager newPieceManager)
    {
        // Base setup
        base.Setup(newTeamColor, newSpriteColor, newPieceManager);
        this.Health += 2;
        this.Damage += 1;
        this.Defense += 2;
        this.Speed += 2;
    }

    protected override void Move()
    {
        base.Move();
        if(CanGetBuff)
        {int Tx = mCurrentCell.mBoardPosition.x;
        int Ty = mCurrentCell.mBoardPosition.y;
        CheckIfKing(Tx-1,Ty);
        CheckIfKing(Tx+1,Ty);
        CheckIfKing(Tx,Ty+1);
        CheckIfKing(Tx,Ty-1);}
    }

    public void CheckIfKing(int x, int y)
    {
        CellState cellState = mCurrentCell.mBoard.ValidateCell(x,y,this);
        if(cellState == CellState.Friendly)
        {
            if(mCurrentCell.mBoard.mAllCells[x,y].mCurrentPiece.GetType() == typeof(King))
            {
                this.Health += 5;
                this.Damage += 3;
                this.Defense += 5;
                this.Speed += 4;
                CanGetBuff = false;
                Debug.Log(this.Health);
            }
        }
    }
}
