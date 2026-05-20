using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class GameManager : MonoBehaviour
{
    public static GameManager GameManagerInstance;

    public ChangeMaterialWhenLevelUp changeMaterialWhenLevelUp;
    public GamePausing gamePausing;
    public ProgressBarController progressBarController;
    public PlayerCollision playerCollision;
    public ToastManager toastManager;

    private bool isPressed = false;
    
    public int amountOfCapsules;
    public int amountToNextLevel;
    public int currentLevel;
    public float basetimeToSpawn;
    public float newLevelTimeAddition;
    public int randomFloorGetStatically;

    public Canvas canvasSettings;
    public AudioSource audioSource;

    // Difficulty Settings
    public enum GameDifficulty { Easy = 0, Medium = 1, Hard = 2 }
    public GameDifficulty currentDifficulty;
    private float difficultyTimeMultiplier;

    void Awake()
    {
        if (GameManagerInstance == null)
        {
            GameManagerInstance = this;
        }
        Time.timeScale = 1;
        changeMaterialWhenLevelUp.ChangeFloor();
        audioSource.Play();
        progressBarController.SetFillAmount(amountToNextLevel);
    }

    private void Start()
    {
        audioSource.volume = PlayerPrefs.GetFloat("musicVolume", 1f);

        // Load difficulty (Defaults to Medium if not set yet)
        currentDifficulty = (GameDifficulty)PlayerPrefs.GetInt("GameDifficulty", 1);
        ApplyDifficultySettings();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && canvasSettings.isActiveAndEnabled == false)
        {
            gamePausing.TogglePause();
        }

        // Cheat code logic
        if (Input.GetKey(KeyCode.H) && Input.GetKeyDown(KeyCode.G))
        {
            isPressed = !isPressed;
            if (isPressed)
            {
                CapsuleSpawner.CapsuleSpawnerInstance.maxAmountOfCapsulesOnField += 1000;
            }
            else
            {
                CapsuleSpawner.CapsuleSpawnerInstance.maxAmountOfCapsulesOnField -= 1000;
            }
        }
        WinCondition();
    }

    public void ApplyDifficultySettings()
    {
        switch (currentDifficulty)
        {
            case GameDifficulty.Easy:
                CapsuleSpawner.CapsuleSpawnerInstance.maxAmountOfCapsulesOnField = 7;
                difficultyTimeMultiplier = 0.50f; 
                break;
            case GameDifficulty.Medium:
                CapsuleSpawner.CapsuleSpawnerInstance.maxAmountOfCapsulesOnField = 6;
                difficultyTimeMultiplier = 0.25f; 
                break;
            case GameDifficulty.Hard:
                CapsuleSpawner.CapsuleSpawnerInstance.maxAmountOfCapsulesOnField = 5;
                difficultyTimeMultiplier = 0.10f; 
                break;
        }
    }

    public void LevelCompletion()
    {
        progressBarController.ResetFilling();
        CapsuleSpawner.CapsuleSpawnerInstance.availableToSpawn = false;
        currentLevel += 1;
        randomFloorGetStatically += 1;
        amountToNextLevel += currentLevel + Random.Range(0, 3);
        RandomproofMaterialChanger();
        
        if (currentLevel % 5 == 1)
        {
            CapsuleSpawner.CapsuleSpawnerInstance.maxAmountOfCapsulesOnField += 1;
        }
        
        progressBarController.SetFillAmount(amountToNextLevel);
        if (playerCollision.backupCapsulesIfOverflow > 0)
        {
            for (int amountOfOverflow = 0; amountOfOverflow < playerCollision.backupCapsulesIfOverflow; amountOfOverflow++)
            {
                progressBarController.CollectItem();
            }
        }
        NextLevel();
    }

    public void RandomproofMaterialChanger()
    {
        var randomFloorGetRandomly = Random.Range(0, 4);
        if (randomFloorGetRandomly == 0)
        {
            changeMaterialWhenLevelUp.ChangeFloor();
            randomFloorGetStatically = 0;
        }
        if (randomFloorGetStatically == 5)
        {
            changeMaterialWhenLevelUp.ChangeFloor();
            randomFloorGetStatically = 0;
        }
    }

    public void WinCondition()
    {
        if (playerCollision.capsulesCollected >= amountToNextLevel)
        {
            LevelCompletion();
            if (!ToastManager.instance.gameObject.activeInHierarchy)
            {
                ToastManager.instance.gameObject.SetActive(true);
            }
            ToastManager.instance.ShowToast("Рівень пройдено!");
        }
    }

    public void NextLevel()
    {
        newLevelTimeAddition += difficultyTimeMultiplier * (currentLevel - 1);
        CapsuleSpawner.CapsuleSpawnerInstance.availableToSpawn = true;
        CapsuleSpawner.CapsuleSpawnerInstance.timeToSpawn = basetimeToSpawn;
        PlayerCollision.PlayerCollisionInstance.capsulesCollected = 0;
        PlayerCollision.PlayerCollisionInstance.capsulesCollected +=
            PlayerCollision.PlayerCollisionInstance.backupCapsulesIfOverflow;
        PlayerCollision.PlayerCollisionInstance.backupCapsulesIfOverflow = 0;
    }
}