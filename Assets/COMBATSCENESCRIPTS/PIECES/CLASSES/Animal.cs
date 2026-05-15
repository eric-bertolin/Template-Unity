using UnityEngine;
using System.Collections.Generic;

public class Animal : Pawn
{
    public int MoveCount = 0;
    public override void Setup(Color newTeamColor, Color32 newSpriteColor, PieceManager newPieceManager)
    {
        base.Setup(newTeamColor, newSpriteColor, newPieceManager);
        this.Health += 4;
        this.Damage += 4;
        this.Speed += 2;
        this.Defense += 4;
        Debug.Log("Animal");
    }

    protected override void Move()
    {
        base.Move();
        MoveCount++;
        if(MoveCount > 5)
        {
            VoltarForma();
        }
    }

    public void VoltarForma()
    {
        int x = mCurrentCell.mBoardPosition.x;
        int y = mCurrentCell.mBoardPosition.y;
        BasePiece newDiabo = mPieceManager.CriaPeca(typeof(Druid),x,y);
        newDiabo.Setup(this.mColor, this.mColor,mPieceManager);
        newDiabo.Place(mCurrentCell.mBoard.mAllCells[x,y]);
        if(this.mColor == Color.white)
        mPieceManager.mWhitePieces.Add(newDiabo);
        else
        mPieceManager.mBlackPieces.Add(newDiabo);
        this.Kill();
        newDiabo.IsSkillPossible = false;
        newDiabo.Health = this.Health;  
    }
}
