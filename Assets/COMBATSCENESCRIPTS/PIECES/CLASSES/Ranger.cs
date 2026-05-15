using UnityEngine;

public class Ranger : Queen
{
    int TurnCountR = 0;
    public override void Setup(Color newTeamColor, Color32 newSpriteColor, PieceManager newPieceManager)
    {
        base.Setup(newTeamColor, newSpriteColor, newPieceManager);
        this.Health += 1;
        this.Damage -= 1;
        this.Speed += 3;
    }

    protected override void Move()
    {
          // First move switch
        mIsFirstMove = false;
        BasePiece Defender = mTargetCell.mCurrentPiece;
        if (Defender != null)
        {
            Defender.Health = AttackDamage(this, Defender);
            if(TurnCountR % 2 != 0)
            {
                mCurrentCell.mCurrentPiece = this;
                voltaProLugar();
                mCurrentCell = cellB;
                transform.position = mCurrentCell.transform.position;
            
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
            }
            else
            {
                if(Defender.Health <= 0)
                {
                     // If there is an enemy piece, remove it
                    mTargetCell.RemovePiece();

                    // Clear current
                    mCurrentCell.mCurrentPiece = null;
                }
                mCurrentCell.mCurrentPiece = this;

                // Move on board
                transform.position = mCurrentCell.transform.position;
                mTargetCell = null;

            }
        }
        if(Defender == null)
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
        TurnCountR++;
        Debug.Log(TurnCountR);
    }
}
