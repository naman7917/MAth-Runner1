using System;
using UnityEngine;

public class Question
{
    public string questionText;
    public int correctAnswer;
    public int[] choices;

    public int[] GetShuffledAnswers()
    {
        var arr = (int[])choices.Clone();
        // simple Fisher-Yates-ish shuffle
        for (int i = 0; i < arr.Length; i++)
        {
            int r = UnityEngine.Random.Range(i, arr.Length);
            int t = arr[r]; arr[r] = arr[i]; arr[i] = t;
        }
        return arr;
    }
}

public class QuestionManager : MonoBehaviour
{
    public static QuestionManager Instance;
    public int difficultyLevel = 1;

    Question lastQuestion = null;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public Question GetNextQuestion()
    {
        // simple generator: multiplication questions, scale with difficulty
        int maxVal = Mathf.Clamp(5 * difficultyLevel, 5, 50);
        int a = UnityEngine.Random.Range(1, maxVal + 1);
        int b = UnityEngine.Random.Range(1, maxVal + 1);
        int correct = a * b;
        int[] choices = new int[3];
        choices[0] = correct;
        choices[1] = correct + UnityEngine.Random.Range(1, Mathf.Max(2, difficultyLevel + 2));
        choices[2] = Mathf.Max(1, correct - UnityEngine.Random.Range(1, Mathf.Max(2, difficultyLevel + 2)));
        var q = new Question() { questionText = $"{a} x {b} = ?", correctAnswer = correct, choices = choices };
        lastQuestion = q;
        return q;
    }

    public int GetLastCorrect()
    {
        if (lastQuestion == null) return -1;
        return lastQuestion.correctAnswer;
    }

    public void IncreaseDifficulty()
    {
        difficultyLevel++;
    }
}
