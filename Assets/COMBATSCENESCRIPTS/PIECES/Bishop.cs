using UnityEngine;
using UnityEngine.UI;

public class Bishop : BasePiece
{
    public override void Setup(Color newTeamColor, Color32 newSpriteColor, PieceManager newPieceManager)
    {
        // Base setup
        base.Setup(newTeamColor, newSpriteColor, newPieceManager);
        this.Health += 0;
        this.Damage += 2;
        this.Speed += 0;
        this.Defense += 2;
        // Bishop stuff
        mMovement = new Vector3Int(0, 0, 7);
    }
}