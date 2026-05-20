using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class PlayerCollision : MonoBehaviour
{
    public static PlayerCollision PlayerCollisionInstance;

    public AmountOfCapsulesCollectedText amountOfCapsulesCollectedTextToChange;
    public GameManager gameManager;
    public ProgressBarController progressBarController;
    public UniqueCapsuleBonusMagnetism uniqueCapsuleBonusMagnetism;
    public UniqueCapsuleBonusInstapoints uniqueCapsuleBonusInstapoints;
    public UniqueCapsuleBonusBiggersize uniqueCapsuleBonusBiggersize;
    public UniqueCapsuleBonusMultiplier uniqueCapsuleBonusMultiplier;
    public UniqueCapsuleBonusInstalevelup uniqueCapsuleBonusInstalevelup;
    public UniqueCapsuleBonusSlowedTime uniqueCapsuleBonusSlowedTime;
    public CurrentBonusText currentBonusText; 
    
    public int capsulesCollected;
    public int allCapsulesCollectedAmount;
    public int backupCapsulesIfOverflow;
    public int normalCapsulePoints;
    public int rareCapsulePoints;
    
    void Awake()
    {
        PlayerCollisionInstance = this;
    }

    void OnCollisionEnter(Collision collisionInfo)
    {
        if (collisionInfo.collider.name is "Capsule(Clone)")
        {
            capsulesCollected += normalCapsulePoints;
            progressBarController.OnItemCollected();
            allCapsulesCollectedAmount += normalCapsulePoints;
            CapsuleSpawner.CapsuleSpawnerInstance.amountOfCapsulesNow -= 1;
            Destroy(collisionInfo.collider.gameObject);
        }
        
        if (collisionInfo.collider.name is "Rare Capsule(Clone)")
        {
            capsulesCollected += rareCapsulePoints;
            for (int capsulePoints = 0; capsulePoints < rareCapsulePoints; capsulePoints++)
            {
                progressBarController.OnItemCollected();
            }
            allCapsulesCollectedAmount += rareCapsulePoints;
            if (capsulesCollected > gameManager.amountToNextLevel)
            {
                backupCapsulesIfOverflow = capsulesCollected - gameManager.amountToNextLevel;
            }
            CapsuleSpawner.CapsuleSpawnerInstance.amountOfCapsulesNow -= 1;
            Destroy(collisionInfo.collider.gameObject);
        }

        if (collisionInfo.collider.name is "Unique Capsule(Clone)")
        {
            int randomizedUniqueCapsuleBonus = Random.Range(0, 6);
            switch (randomizedUniqueCapsuleBonus)
            {
                case 0:
                    uniqueCapsuleBonusInstapoints.AddPoints();
                    if (capsulesCollected > gameManager.amountToNextLevel)
                    {
                        backupCapsulesIfOverflow = capsulesCollected - gameManager.amountToNextLevel;
                    }
                    currentBonusText.AddBuff($"+{uniqueCapsuleBonusInstapoints.amountToAddUponUniqueCapsule} очків", 3f, false);
                    break;
                case 1:
                    StartCoroutine(uniqueCapsuleBonusMagnetism.Magnetism());
                    currentBonusText.AddBuff("Магнетизм", uniqueCapsuleBonusMagnetism.bonusDurationTimeMagnetism);
                    break;
                case 2:
                    StartCoroutine(uniqueCapsuleBonusBiggersize.MakeCharacterBigger());
                    currentBonusText.AddBuff("Збільшення персонажа", uniqueCapsuleBonusBiggersize.bonusDurationTimeBiggersize);
                    break;
                case 3:
                    StartCoroutine(uniqueCapsuleBonusMultiplier.PointMultiplication());
                    currentBonusText.AddBuff($"Мультиплікатор x{uniqueCapsuleBonusMultiplier.multiplier}", uniqueCapsuleBonusMultiplier.bonusDurationTimeMultiplier);
                    break;
                case 4:
                    uniqueCapsuleBonusInstalevelup.InstaLevelUp();
                    currentBonusText.AddBuff("Моментальне підвищення рівня", 3f, false);
                    break;
                case 5:
                    StartCoroutine(uniqueCapsuleBonusSlowedTime.SlowingTime());
                    currentBonusText.AddBuff("Уповільнення часу", uniqueCapsuleBonusSlowedTime.bonusDurationTimeSlowedtime);
                    break;
            }
            Destroy(collisionInfo.collider.gameObject);
        }
    }
}