using System;
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "TEAM", menuName = "Scriptable Objects/TEAM")]
public class TEAM : ScriptableObject
{
    public String[] piecesNames;
    public Vector2Int[] Positions;
    public float[] levels;

}
