using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSettings : MonoBehaviour
{
    public static GameSettings GameSettingsInstance;
    public GameObject settingsMenuUI;

    [Header("Scene Navigation")]
    [Tooltip("Enter the Build Index of your SceneGame here")]
    public int gameSceneIndex = 3; // Ensure this points to your actual game scene

    void Awake()
    {
        if (GameSettingsInstance == null)
        {
            GameSettingsInstance = this;
        }
    }

    void Start()
    {
        if (settingsMenuUI != null)
        {
            settingsMenuUI.SetActive(false);
        }
    }

    // --- Difficulty Settings UI Links ---
    // Connect these to your Easy, Medium, and Hard buttons in SceneDifficulty
    public void SetDifficultyEasy()
    {
        PlayerPrefs.SetInt("GameDifficulty", 0);
        ApplyDifficultyAndStart();
    }

    public void SetDifficultyMedium()
    {
        PlayerPrefs.SetInt("GameDifficulty", 1);
        ApplyDifficultyAndStart();
    }

    public void SetDifficultyHard()
    {
        PlayerPrefs.SetInt("GameDifficulty", 2);
        ApplyDifficultyAndStart();
    }

    private void ApplyDifficultyAndStart()
    {
        // If GameManager exists, we are paused in the middle of a game (changing settings mid-game)
        if (GameManager.GameManagerInstance != null)
        {
            GameManager.GameManagerInstance.currentDifficulty = (GameManager.GameDifficulty)PlayerPrefs.GetInt("GameDifficulty");
            GameManager.GameManagerInstance.ApplyDifficultySettings();
        }
        else
        {
            // We are in the menu scene. Unpause audio and start the game!
            if (AudioListener.pause)
            {
                AudioListener.pause = false;
            }
            SceneManager.LoadScene(gameSceneIndex);
        }
    }
}