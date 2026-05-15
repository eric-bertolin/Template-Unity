using UnityEngine;

public class Paladin : Knight
{
    public override void Setup(Color newTeamColor, Color32 newSpriteColor, PieceManager newPieceManager)
    {
        base.Setup(newTeamColor, newSpriteColor, newPieceManager);
        this.Health += 4;
        this.Damage += 2;
        this.Defense += 2;
    }
}
