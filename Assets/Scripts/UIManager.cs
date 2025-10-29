using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public TextMeshProUGUI questionText;
    public TextMeshProUGUI scoreText;

    int score = 0;
    int currentCorrect = -1;

    void Awake() { if (Instance == null) Instance = this; else Destroy(gameObject); }

    public void ShowQuestion(string q, int correctAnswer)
    {
        currentCorrect = correctAnswer;
        if (questionText != null) questionText.text = q;
    }

    public void AddScore(int val)
    {
        score += val;
        if (scoreText != null) scoreText.text = "Score: " + score.ToString();
    }

    public int GetCurrentCorrect() => currentCorrect;
}
