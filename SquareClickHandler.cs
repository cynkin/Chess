using UnityEngine;
using UnityEngine.UI;

public class SquareClick : MonoBehaviour
{
    public int index; 
    private Button button;

    void Start()
    {
        button = GetComponent<Button>();
        if (button == null)
        {
            button = gameObject.AddComponent<Button>();
        }

        button.onClick.AddListener(OnSquareClick);
    }

    void OnSquareClick()
    {
        if (BitboardBoardManager.Instance != null)
        {
            BitboardBoardManager.Instance.OnSquareClicked(index);
        }
        else
        {
            Debug.LogWarning("BitboardBoardManager instance not found.");
        }
    }
}
