using Unity.VisualScripting;
using UnityEngine;

public class Artificer : Pawn
{
    public override void Setup(Color newTeamColor, Color32 newSpriteColor, PieceManager newPieceManager)
    {
        base.Setup(newTeamColor, newSpriteColor, newPieceManager);
        IsSkillPossible = true;
       // UITExt.text = "OIII"; 
    }
    public override void Skill()
    {
        base.Skill();
        int x = mCurrentCell.mBoardPosition.x;
        int y = mCurrentCell.mBoardPosition.y + 1;
        CellState cellState = CellState.None;
        cellState = mCurrentCell.mBoard.ValidateCell(x,y, this);
        if(cellState == CellState.Free)
        {
            BasePiece newTorre = mPieceManager.CriaPeca(typeof(Rook),x,y);
            newTorre.Setup(this.mColor, this.mColor,mPieceManager);
            newTorre.Place(mCurrentCell.mBoard.mAllCells[x,y]);
            if(this.mColor == Color.white)
            mPieceManager.mWhitePieces.Add(newTorre);
            else
            mPieceManager.mBlackPieces.Add(newTorre);
            this.IsSkillPossible = false;
        }
        
    }

}
