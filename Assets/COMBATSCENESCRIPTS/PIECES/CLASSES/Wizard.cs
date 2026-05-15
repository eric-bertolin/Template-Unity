using UnityEngine;
using System.Collections.Generic;

public class Wizard : Pawn
{
        public override void Setup(Color newTeamColor, Color32 newSpriteColor, PieceManager newPieceManager)
    {
        // Base setup
        base.Setup(newTeamColor, newSpriteColor, newPieceManager);
        this.Health += 0;
        this.Damage += 2;
        this.Speed += 0;
        this.Defense += 0;
        this.IsSkillPossible = true;
    }

    public override void Skill()
    {
        base.Skill();
        List<BasePiece> list = GetLista(this,true);
        for(int i = 0; i < list.Count; i++)
        {
            list[i].Health -= list[i].Health/2;
        }
        IsSkillPossible = false;
    }
}
