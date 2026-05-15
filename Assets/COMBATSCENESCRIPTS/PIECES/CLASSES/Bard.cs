using UnityEngine;

public class Bard : Pawn
{
    public override void Setup(Color newTeamColor, Color32 newSpriteColor, PieceManager newPieceManager)
    {
        base.Setup(newTeamColor, newSpriteColor, newPieceManager);
        this.Health += 0;
        this.Damage += 0;
        this.Speed += 4;
        this.Defense += 0;
    }
}
