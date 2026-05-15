
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;

// New
public enum CellState
{
    None,
    Friendly,
    Enemy,
    Free,
    OutOfBounds
}

public class Board : MonoBehaviour
{
    public GameObject mCellPrefab;
    public int numFileirasY = 8;
    //SEMPRE PAR
    public int numColunasX = 8;

    public List<Vector3Int> CellsVazias;
    
    [HideInInspector]
    public Cell[,] mAllCells = new Cell[20,20];

    // We create the board here, no surprise
    public void Create()
    {
        #region Create
        for (int y = 0; y < numFileirasY; y++)
        {
            for (int x = 0; x < numColunasX; x++)
            {       
                if(!isInCelulasVazias(x,y))           
                {// Create the cell
                GameObject newCell = Instantiate(mCellPrefab, transform);

                // Position
                RectTransform rectTransform = newCell.GetComponent<RectTransform>();
                rectTransform.anchoredPosition = new Vector2((x * 100) + 50, (y * 100) + 50);

                // Setup
                mAllCells[x, y] = newCell.GetComponent<Cell>();
                mAllCells[x, y].Setup(new Vector2Int(x, y), this);}
            }
        }
        #endregion

        #region Color
        for (int x = 0; x < numColunasX; x += 2)
        {
            for (int y = 0; y < numFileirasY; y++)
            {   
                // Offset for every other line
                int offset = (y % 2 != 0) ? 0 : 1;
                int finalX = x + offset;

                // Color
                if(!isInCelulasVazias(finalX,y))
                {
                    // Mesmo Sprite mas muda a cor
                   // mAllCells[finalX, y].GetComponent<Image>().color = new Color32(230, 220, 187, 255);

                   //muda o sprite
                   Cell cell = mAllCells[finalX, y].GetComponent<Cell>();
                   cell.ChangeSprite();
                }
            }
        }
        #endregion
    }

    // New
    public CellState ValidateCell(int targetX, int targetY, BasePiece checkingPiece)
    {
        // Bounds check
        if (targetX < 0 || targetX > numColunasX - 1)
            return CellState.OutOfBounds;

        if (targetY < 0 || targetY > numFileirasY - 1)
            return CellState.OutOfBounds;
        if(isInCelulasVazias(targetX,targetY))
            return CellState.OutOfBounds;
        // Get cell
        Cell targetCell = mAllCells[targetX, targetY];
        // If the cell has a piece
        if (targetCell.mCurrentPiece != null)
        {
            // If friendly
            if (checkingPiece.mColor == targetCell.mCurrentPiece.mColor)
                return CellState.Friendly;

            // If enemy
            if (checkingPiece.mColor != targetCell.mCurrentPiece.mColor)
                return CellState.Enemy;
        }

        return CellState.Free;
    }

    public bool isInCelulasVazias(int x, int y)
    {
        foreach(Vector3Int vector in CellsVazias)
        {
            if(vector.x == x && vector.y == y)
            return true;
        }
         return false;
    }
}