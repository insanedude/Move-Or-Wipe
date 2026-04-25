using System;
using TMPro;
using UnityEngine;

public class CurrentBonusText : MonoBehaviour
{
    public TextMeshProUGUI currentBonusTextOnScreen;
    public CurrentBonusText currentBonusTextInstance;

    private void Awake()
    {
        if (currentBonusTextInstance == null)
        {
            currentBonusTextInstance = this;
        }

        currentBonusTextOnScreen.text = "";
        // baseTimeTextOnScreen.text = $"Спавн капсули через:\n{CapsuleSpawner.CapsuleSpawnerInstance.timeToSpawn}\nсекунди";
    }
}
