
/**************************************************************
- This script is attached to the GameManager object in the scene
- Its purpose is to manage game state, update the score, and set the UI heading
*
- Arthur Phythian
- [12/11/26 v1.0]
**************************************************************/

using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;
    [SerializeField] private string headingTitle = "Game Title";

    private float elapsedTime = 0f;
    public static bool gameOver;
    private float score = 0f;
    public float scoreMultiplier = 10f;
    private Label scoreText;
    private Label headingText;

    // Restart button variables
    private Button restartButton;
    private bool restartReady;

    // Audio source
    private AudioSource audioSource;

    // Start is called once before the first execution of Update
    void Start()
    {
        gameOver = false;
        restartReady = false;

        // Get the AudioSource component
        audioSource = GetComponent<AudioSource>();

        if (uiDocument == null)
        {
            Debug.LogWarning("GameManager: UIDocument is not assigned.", this);
            return;
        }

        var root = uiDocument.rootVisualElement;
        scoreText = root.Q<Label>("scoreLabel");
        headingText = root.Q<Label>("headingLabel");

        if (headingText != null)
        {
            headingText.text = headingTitle;
        }

        // Find the Restart button
        restartButton = root.Q<Button>("RestartButton");

        if (restartButton != null)
        {
            // Hide Restart button at the beginning
            restartButton.style.display = DisplayStyle.None;

            // Make Restart button reload the scene
            restartButton.clicked += ReloadScene;
        }
        else
        {
            Debug.LogWarning("RestartButton was not found!", this);
        }
    }

    // Update is called once per frame
    void Update()
    {
        Scorekeeper();
    }

    private void Scorekeeper()
    {
        if (!gameOver && scoreText != null)
        {
            elapsedTime += Time.deltaTime;
            score = elapsedTime * scoreMultiplier;
            scoreText.text = "Score: " + score;
        }
        else
        {
            RestartGame();
        }
    }

    // Show Restart button and play audio when the game ends
    private void RestartGame()
    {
        if (!restartReady && restartButton != null)
        {
            restartButton.style.display = DisplayStyle.Flex;

            // Play game over audio
            if (audioSource != null)
            {
                audioSource.Play();
            }

            restartReady = true;
        }
    }

    // Reload the current scene
    private void ReloadScene()
    {
        gameOver = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
