using UnityEngine;

public class Diabrete : Pawn
{
    public override void Setup(Color newTeamColor, Color32 newSpriteColor, PieceManager newPieceManager)
    {
        base.Setup(newTeamColor, newSpriteColor, newPieceManager);
        this.Health += 2;
        this.Damage += 1;
        this.Speed += 1;
        this.Defense += 2;
    }
}
