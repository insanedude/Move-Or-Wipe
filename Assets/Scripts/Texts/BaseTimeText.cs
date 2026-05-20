using System;
using TMPro;
using UnityEngine;

public class BaseTimeText : MonoBehaviour
{
    public TextMeshProUGUI baseTimeTextOnScreen;
    
    void Update()
    {
        // Added :F1 to format the float to 1 decimal place
        baseTimeTextOnScreen.text = $"Спавн капсули через:\n{CapsuleSpawner.CapsuleSpawnerInstance.timeToSpawn:F1}\nсекунди";
    }
}