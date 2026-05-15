using System.Collections.Generic;
using UnityEngine;

public class Cleric : Bishop
{
    public override void Setup(Color newTeamColor, Color32 newSpriteColor, PieceManager newPieceManager)
    {
        // Base setup
        base.Setup(newTeamColor, newSpriteColor, newPieceManager);
        this.Health += 2;
        this.Damage += 0;
        this.Speed += 0;
        this.Defense += 2;
        this.IsSkillPossible = true;
    }

    public override void Skill()
    {
        base.Skill();
        List<BasePiece> list = GetLista(this,false);
        for(int i = 0; i < list.Count; i++)
        {
            Debug.Log("Vida antes" + list[i].Health);
            list[i].Health += list[i].Health/2;
            Debug.Log("Vida depois" + list[i].Health);
        }
        IsSkillPossible = false;
    }

}
