using UnityEngine;
using UnityEngine.UI;

public class BoardInitializer : MonoBehaviour
{
    public Transform boardPanel;
    public Color lightColor = new Color(0.93f, 0.93f, 0.82f);
    public Color darkColor = new Color(0.46f, 0.59f, 0.34f);

    void Start()
    {
        InitializeBoard();
        
        if (HighlightManager.Instance != null)
        {
            HighlightManager.Instance.InitializeDefaults(boardPanel);
        }
        else
        {
            Debug.LogError("HighlightManager not found!");
        }
    }

    void InitializeBoard()
    {
        if (boardPanel == null)
        {
            Debug.LogError("boardPanel not assigned!");
            return;
        }

        int childCount = boardPanel.childCount;
        if (childCount != 64)
            Debug.LogWarning($"Expected 64 squares, found {childCount}");

        for (int i = 0; i < childCount; i++)
        {
            Transform square = boardPanel.GetChild(i);
            Image img = square.GetComponent<Image>();
            if (img == null) continue;

            int row = i / 8;
            int col = i % 8;
            bool isLight = (row + col) % 2 == 0;
            img.color = isLight ? lightColor : darkColor;

            var click = square.GetComponent<SquareClick>();
            if (click == null) click = square.gameObject.AddComponent<SquareClick>();
            click.index = i;
        }

        Debug.Log("Board initialized");
    }
}
