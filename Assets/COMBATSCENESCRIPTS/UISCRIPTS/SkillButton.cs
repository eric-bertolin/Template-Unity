using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class SkillButton : MonoBehaviour
{
    public PieceManager pieceManager;
    public GameObject ChoosePiecePanel;
    public TextMeshProUGUI text;
    public GameObject ChoosePrefab;
    public Transform Grid;
    bool isInicialState = true;
    public void Skill()
    {
        if (isInicialState)
        {
            ChoosePiecePanel.SetActive(true);
            text.text = "Back";
            show();
            isInicialState = false;
        }
        else if(!isInicialState)
        {
            ChoosePiecePanel.SetActive(false);
            text.text = "Skill";
            isInicialState = true;
            
        }
    }

    public void show()
    {
        foreach(BasePiece piece in pieceManager.mWhitePieces)
        {
            if (piece.IsSkillPossible && !pieceManager.isBlackTurn)
            {
                GameObject newobj = Instantiate(ChoosePrefab, Grid);
                Button choose = newobj.GetComponent<Button>();
                if(piece.UITExt)
                choose.GetComponentInChildren<TextMeshProUGUI>().text = piece.UITExt.text;
                if(piece.UIimage)
                choose.GetComponentInChildren<Image>().sprite = piece.UIimage;
                choose.onClick.AddListener(() => piece.Skill());
                newobj.transform.localPosition = Vector2.zero;
                choose.onClick.AddListener(() => Destroy(newobj));
                piece.IsSkillPossible = false;
            }
        }
    }
}
