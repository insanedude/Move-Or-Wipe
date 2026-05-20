using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CurrentBonusText : MonoBehaviour
{
    // This variable name stays exactly the same so your Inspector link doesn't break
    public TMP_Text currentBonusTextOnScreen;

    private class ActiveBuff
    {
        public string buffName;
        public float remainingTime;
    }

    private List<ActiveBuff> activeBuffs = new List<ActiveBuff>();

    void Update()
    {
        if (activeBuffs.Count == 0)
        {
            currentBonusTextOnScreen.text = "";
            return;
        }

        string displayText = "";
        
        for (int i = activeBuffs.Count - 1; i >= 0; i--)
        {
            activeBuffs[i].remainingTime -= Time.deltaTime;
            
            if (activeBuffs[i].remainingTime <= 0)
            {
                activeBuffs.RemoveAt(i);
            }
            else
            {
                displayText += $"{activeBuffs[i].buffName}: {activeBuffs[i].remainingTime:F1} секунд\n";
            }
        }

        currentBonusTextOnScreen.text = displayText;
    }

    public void AddBuff(string name, float duration, bool refreshIfExists = true)
    {
        if (refreshIfExists)
        {
            ActiveBuff existingBuff = activeBuffs.Find(b => b.buffName == name);
            if (existingBuff != null)
            {
                existingBuff.remainingTime = duration; 
                return;
            }
        }
        
        activeBuffs.Add(new ActiveBuff { buffName = name, remainingTime = duration });
    }
}