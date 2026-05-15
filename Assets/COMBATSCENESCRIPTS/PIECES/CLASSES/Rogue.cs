using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Rogue : Pawn
{
    public override void Setup(Color newTeamColor, Color32 newSpriteColor, PieceManager newPieceManager)
    {
        // Base setup
        base.Setup(newTeamColor, newSpriteColor, newPieceManager);
        this.Health += 0;
        this.Damage += 2;
        this.Defense += 0;
        this.Speed += 5;
    }
    public override void CheckForPromotion()
    {
        // Target position
        int currentX = mCurrentCell.mBoardPosition.x;
        int currentY = mCurrentCell.mBoardPosition.y;

        // Check if pawn has reached the end of the board
        CellState cellState = mCurrentCell.mBoard.ValidateCell(currentX, currentY + mMovement.y, this);

        if (cellState == CellState.OutOfBounds)
        {
            Color spriteColor = GetComponent<Image>().color;
            mPieceManager.PromoteRogue(this, mCurrentCell, mColor, spriteColor);
        }
    }

}
