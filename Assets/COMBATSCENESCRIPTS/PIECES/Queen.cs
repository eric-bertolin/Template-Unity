using UnityEngine;
using UnityEngine.UI;

public class Queen : BasePiece
{
    public override void Setup(Color newTeamColor, Color32 newSpriteColor, PieceManager newPieceManager)
    {
        // Base setup
        base.Setup(newTeamColor, newSpriteColor, newPieceManager);
        this.Health += 2f;
        this.Damage += 2f;
        this.Defense = 0f;
        this.Speed += 0.5f;
        // Queen stuff
        mMovement = new Vector3Int(7, 7, 7);

    }
}