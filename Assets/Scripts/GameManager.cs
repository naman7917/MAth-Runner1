using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public PlayerController player;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void OnPlayerPassedGate(GateController gate)
    {
        int lastCorrect = QuestionManager.Instance.GetLastCorrect();
        bool correct = (gate.answerValue == lastCorrect);
        if (correct)
        {
            UIManager.Instance.AddScore(10);
            QuestionManager.Instance.IncreaseDifficulty();
            Analytics.LogEvent("Answer", $"result=correct;chosen={gate.answerValue};correct={lastCorrect};difficulty={QuestionManager.Instance.difficultyLevel}");
            // TODO: play correct effects (particles, sound)
        }
        else
        {
            UIManager.Instance.AddScore(-5);
            Analytics.LogEvent("Answer", $"result=wrong;chosen={gate.answerValue};correct={lastCorrect};difficulty={QuestionManager.Instance.difficultyLevel}");
            // TODO: play wrong effects
        }
    }
}
