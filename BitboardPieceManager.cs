using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class BitboardPieceManager : MonoBehaviour
{
    public static BitboardPieceManager Instance;
    
    [System.Serializable]
    public struct PieceSprite 
    { 
        public string name; 
        public Sprite sprite; 
    }
    
    public Transform boardPanel;
    public List<PieceSprite> pieceSprites;
    private Dictionary<string, Sprite> spriteDict = new Dictionary<string, Sprite>();
    
    void Awake()
    {
        Instance = this;
    }
    
    void Start()
    {
        foreach (var p in pieceSprites) 
            spriteDict[p.name] = p.sprite;
        
        if (BitboardData.Instance != null) 
            UpdatePiecesFromBitboards();
        else 
            Debug.LogError("BitboardData not found!");
    }
    
    public void UpdatePiecesFromBitboards()
    {
        if (BitboardData.Instance == null || boardPanel == null) return;
        
        // Clear all existing pieces
        for (int i = 0; i < boardPanel.childCount; i++)
        {
            Transform square = boardPanel.GetChild(i);
            Transform existing = square.Find("PieceImage");
            if (existing != null) Destroy(existing.gameObject);
        }
        
        // Place pieces based on bitboards
        for (int square = 0; square < 64; square++)
        {
            char piece = BitboardData.Instance.GetPieceAt(square);
            if (piece != ' ')
            {
                Transform squareTransform = boardPanel.GetChild(square);
                CreatePieceImage(squareTransform, GetPieceCode(piece));
            }
        }
        
        Debug.Log("Pieces updated from bitboards");
    }
    
    string GetPieceCode(char piece)
    {
        Debug.Log(piece);
        bool isWhite = char.IsUpper(piece);
        char pieceType = char.ToLower(piece);
        string color = isWhite ? "w" : "b";
        return color + pieceType;
    }
    
    void CreatePieceImage(Transform square, string pieceCode)
    {
        if (!spriteDict.ContainsKey(pieceCode))
        {
            Debug.LogWarning($"Sprite not found for piece: {pieceCode}");
            return;
        }
        
        GameObject imgObj = new GameObject("PieceImage", typeof(RectTransform), typeof(Image));
        imgObj.transform.SetParent(square, false);
        
        Image img = imgObj.GetComponent<Image>();
        img.sprite = spriteDict[pieceCode];
        img.raycastTarget = false;
        img.preserveAspect = true;
        RectTransform rt = imgObj.GetComponent<RectTransform>();

        rt.sizeDelta = Vector2.zero;
        if (pieceCode == "wp" || pieceCode == "bp") // white/black pawn
        {
            // 12% inset: 0.12 to 0.88
            rt.anchorMin = new Vector2(0.14f, 0.14f);
            rt.anchorMax = new Vector2(0.86f, 0.86f);

            rt.anchoredPosition = new Vector2(0, -4f); // down by 10 pixels
        }
        else if (pieceCode == "wr" || pieceCode == "br") // white/black rook
        {
            // 12% inset: 0.12 to 0.88
            rt.anchorMin = new Vector2(0.12f, 0.12f);
            rt.anchorMax = new Vector2(0.88f, 0.88f);

            rt.anchoredPosition = new Vector2(0, -2f);
        }
        else
        {
            // 10% inset: 0.10 to 0.90 (or adjust for your preferred look)
            rt.anchorMin = new Vector2(0.10f, 0.10f);
            rt.anchorMax = new Vector2(0.90f, 0.90f);

            rt.anchoredPosition = new Vector2(0, -2f);
        }
    }
}
