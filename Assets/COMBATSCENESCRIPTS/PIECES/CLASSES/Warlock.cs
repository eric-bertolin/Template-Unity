using System.Collections.Generic;
using UnityEngine;

public class Warlock : Bishop
{
    public override void Setup(Color newTeamColor, Color32 newSpriteColor, PieceManager newPieceManager)
    {
        base.Setup(newTeamColor, newSpriteColor, newPieceManager);
        this.Health += 1;
        this.Damage += 2;
        this.Speed += 0;
        this.Defense += 0;
    }
    public void OnDying()
    {
        int x = mCurrentCell.mBoardPosition.x;
        int y = mCurrentCell.mBoardPosition.y;
        BasePiece newDiabo = mPieceManager.CriaPeca(typeof(Diabrete),x,y);
        newDiabo.Setup(this.mColor, this.mColor,mPieceManager);
        newDiabo.Place(mCurrentCell.mBoard.mAllCells[x,y]);
        List<BasePiece> list = GetLista(this,false);
        list.Add(newDiabo);
        if(this.mColor == Color.white)
        mPieceManager.mWhitePieces.Add(newDiabo);
        else
        mPieceManager.mBlackPieces.Add(newDiabo);
    }

    public override void Kill()
    {
        base.Kill();
        OnDying();
    }
}
