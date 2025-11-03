using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class PieceManager : MonoBehaviour
{
    [System.Serializable]
    public struct PieceSprite
    {
        public string name;
        public Sprite sprite;
    }

    public Transform boardPanel; // Parent with all 64 squares
    public List<PieceSprite> pieceSprites;

    // Dictionary for quick sprite lookup
    private Dictionary<string, Sprite> spriteDict = new Dictionary<string, Sprite>();

    void Start()
    {
        foreach (var p in pieceSprites)
            spriteDict[p.name] = p.sprite;

        InitializePieces();
    }

    void InitializePieces()
    {
        // Classic chess setup
        string[] startPosition = {
            "br","bn","bb","bq","bk","bb","bn","br",
            "bp","bp","bp","bp","bp","bp","bp","bp",
            "","","","","","","","",
            "","","","","","","","",
            "","","","","","","","",
            "","","","","","","","",
            "wp","wp","wp","wp","wp","wp","wp","wp",
            "wr","wn","wb","wq","wk","wb","wn","wr"
        };

        int index = 0;
        foreach (Transform square in boardPanel)
        {
            string pieceCode = startPosition[index];
            Transform existing = square.Find("PieceImage");

            if (existing != null) Destroy(existing.gameObject);

            if (pieceCode != "")
            {
                GameObject imgObj = new GameObject("PieceImage", typeof(RectTransform), typeof(Image));
                imgObj.transform.SetParent(square, false);

                Image img = imgObj.GetComponent<Image>();
                img.sprite = spriteDict[pieceCode];
                img.preserveAspect = true;
            }
            index++;
        }

        Debug.Log("Pieces placed on board.");
    }
}
