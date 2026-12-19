using UnityEngine;
using TMPro;

public class H4XNumberPlate : MonoBehaviour
{
    public TextMeshPro plateText;
    public string plateString = "H4X";
    public Color textColor = Color.black;

    void Start()
    {
        ApplyPlate();
    }

    public void ApplyPlate()
    {
        if (plateText != null)
        {
            plateText.text = plateString;
            plateText.color = textColor;
            plateText.fontStyle = FontStyles.Bold;
        }
    }
}
