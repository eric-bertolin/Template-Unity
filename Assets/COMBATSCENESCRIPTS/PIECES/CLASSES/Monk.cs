using UnityEngine;

public class Monk : Bishop
{
    public override void Setup(Color newTeamColor, Color32 newSpriteColor, PieceManager newPieceManager)
    {
        // Base setup
        base.Setup(newTeamColor, newSpriteColor, newPieceManager);
        this.Health += 3;
        this.Damage += 2;
        this.Defense += 2f;
        this.Speed += 4;
    }


}
