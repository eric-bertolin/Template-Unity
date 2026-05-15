using UnityEngine;

public class Barbarian : Pawn
{
    public override void Setup(Color newTeamColor, Color32 newSpriteColor, PieceManager newPieceManager)
    {
        base.Setup(newTeamColor, newSpriteColor, newPieceManager);
        this.Health += 2;
        this.Damage += 1;
        this.Speed += 0;
        this.Defense += 1;
    }

}
