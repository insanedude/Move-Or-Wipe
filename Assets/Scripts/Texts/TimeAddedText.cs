using TMPro;
using UnityEngine;

public class TimeAddedText : MonoBehaviour
{
    public TextMeshProUGUI timeAddedText;
    
    void Update()
    {
        // Added :F1 to format the bonus time float to 1 decimal place
        timeAddedText.text = GameManager.GameManagerInstance.newLevelTimeAddition <= 0f 
            ? "0" 
            : $"Бонусний час:\n{GameManager.GameManagerInstance.newLevelTimeAddition:F1}";
    }
}