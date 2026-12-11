using UnityEngine;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;

    private float elapsedTime = 0f;
    public static bool gameOver;
    private float score = 0f;
    public float scoreMultiplier = 10f;
    private Label scoreText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText = uiDocument.rootVisualElement.Q<Label>("scoreLabel");
    }

    // Update is called once per frame
    void Update()
    {
        Scorekeeper();
    }

    private void Scorekeeper()
    {
        if (!gameOver)
        {
            elapsedTime += Time.deltaTime;
            score = elapsedTime * scoreMultiplier;
            scoreText.text = "Score: " + score;
        }
    }
}