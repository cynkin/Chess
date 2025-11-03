using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class HighlightManager : MonoBehaviour
{
    public static HighlightManager Instance;
    public Color selectColorLight = new Color(0.97f, 0.97f, 0.67f, 1f);  
    public Color selectColorDark = new Color(0.73f, 0.73f, 0.42f, 1f);   

    private Image[] squareImages;
    private Color[] defaultColors;
    private GameObject[] moveDots;
    private GameObject[] captureCircles; 
    private bool initialized = false;

    void Awake() { Instance = this; }

    public bool IsInitialized() => initialized;

    public void InitializeDefaults(Transform boardPanel)
    {
        if (boardPanel == null)
        {
            Debug.LogError("boardPanel is null");
            return;
        }

        int count = boardPanel.childCount;
        squareImages = new Image[count];
        defaultColors = new Color[count];
        moveDots = new GameObject[count];
        captureCircles = new GameObject[count];

        for (int i = 0; i < count; i++)
        {
            Transform square = boardPanel.GetChild(i);
            squareImages[i] = square.GetComponent<Image>();
            defaultColors[i] = squareImages[i] != null ? squareImages[i].color : Color.clear;
            
            // Find MoveDot
            Transform dotTrans = square.Find("MoveDot");
            if (dotTrans == null)
            {
                foreach (Transform child in square)
                {
                    if (child.name.ToLower().Contains("dot"))
                    {
                        dotTrans = child;
                        break;
                    }
                }
            }
            moveDots[i] = dotTrans != null ? dotTrans.gameObject : null;
            if (moveDots[i] != null)
                moveDots[i].SetActive(false);

            // Find CaptureCircle 
            Transform circleTrans = square.Find("CaptureCircle");
            if (circleTrans == null)
            {
                foreach (Transform child in square)
                {
                    if (child.name.ToLower().Contains("capture") || child.name.ToLower().Contains("circle") || child.name.ToLower().Contains("ring"))
                    {
                        circleTrans = child;
                        break;
                    }
                }
            }
            captureCircles[i] = circleTrans != null ? circleTrans.gameObject : null;
            if (captureCircles[i] != null)
                captureCircles[i].SetActive(false);
        }

        initialized = true;
        Debug.Log($"HighlightManager initialized: {count} squares");
    }

    public void ClearAll()
    {
        if (!initialized) return;
        
        for (int i = 0; i < squareImages.Length; i++)
        {
            if (squareImages[i] != null)
                squareImages[i].color = defaultColors[i];
            if (moveDots[i] != null)
                moveDots[i].SetActive(false);
            if (captureCircles[i] != null) 
                captureCircles[i].SetActive(false);
        }
    }

    public void HighlightSelected(int index)
    {
        if (!initialized || index < 0 || index >= squareImages.Length) return;
        
        int row = index / 8;
        int col = index % 8;
        bool isLight = ((row + col) % 2 == 0);
        
        if (squareImages[index] != null)
            squareImages[index].color = isLight ? selectColorLight : selectColorDark;
    }

    public void ShowDots(List<int> validMoves, int selectedSquare)
    {
        if (!initialized || moveDots == null) return;
        
        foreach (int idx in validMoves)
        {
            if (idx == selectedSquare) continue;
            
            if (idx >= 0 && idx < moveDots.Length)
            {
                // Check if there's a piece on this square (capture move)
                bool isCapture = BitboardData.Instance.GetPieceAt(idx) != ' ';
                
                if (isCapture && captureCircles[idx] != null)
                {
                    captureCircles[idx].SetActive(true); // Show ring
                }
                else if (!isCapture && moveDots[idx] != null)
                {
                    moveDots[idx].SetActive(true); // Show dot
                }
            }
        }
    }
}
