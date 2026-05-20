using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class StartAfterGuide : MonoBehaviour
{
    public static StartAfterGuide StartAfterGuideInstance;
    public TMP_InputField inputFieldUsername;
    public static string InputedUsername;

    [Header("Scene Navigation")]
    [Tooltip("Enter the Build Index of your SceneDifficulty here")]
    public int difficultySceneIndex = 2; // Change this in the Inspector to match your Build Settings!

    private void Awake()
    {
        if (StartAfterGuideInstance == null)
        {
            StartAfterGuideInstance = this;
        }
    }

    void Start()
    {
        if (inputFieldUsername == null)
        {
            inputFieldUsername = GameObject.Find("UsernameInputField").GetComponent<TMP_InputField>();
        }
    }

    // Attach this to the "Continue" or "Next" button in your Guide scene
    public void ButtonContinueToDifficulty()
    {
        if (inputFieldUsername.text.Length <= 12)
        {
            if (inputFieldUsername.text != "")
            {
                InputedUsername = inputFieldUsername.text;
                
                // Load the new Difficulty Scene
                SceneManager.LoadScene(difficultySceneIndex);
            }
            else
            {
                Debug.Log("InputField is empty");
            }
        }
        else
        {
            inputFieldUsername.text = "";
            Debug.Log("InputField is too long");
        }
    }
}