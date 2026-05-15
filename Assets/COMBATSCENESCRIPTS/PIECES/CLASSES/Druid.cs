using UnityEngine;
using System.Collections.Generic;

public class Druid : Bishop
{
    public override void Setup(Color newTeamColor, Color32 newSpriteColor, PieceManager newPieceManager)
    {
        base.Setup(newTeamColor, newSpriteColor, newPieceManager);
        this.Health += 2;
        this.Damage += 2;
        this.Speed += 0;
        this.Defense += 2;
        this.IsSkillPossible = true;
    }

    public override void Skill()
    {
        base.Skill();
        int x = mCurrentCell.mBoardPosition.x;
        int y = mCurrentCell.mBoardPosition.y;
        BasePiece newDiabo = mPieceManager.CriaPeca(typeof(Animal),x,y);
        newDiabo.Setup(this.mColor, this.mColor,mPieceManager);
        newDiabo.Place(mCurrentCell.mBoard.mAllCells[x,y]);
        if(this.mColor == Color.white)
        mPieceManager.mWhitePieces.Add(newDiabo);
        else
        mPieceManager.mBlackPieces.Add(newDiabo);
        this.Kill();
        this.IsSkillPossible = false;
    }


}
