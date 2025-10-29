using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject gatePrefab;
    public float spawnInterval = 2.5f; // seconds between questions (or distance-based)
    public float spawnDistance = 30f; // how far ahead to spawn
    public PlayerController player;
    float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnQuestionGates();
            timer = 0;
        }
    }

    void SpawnQuestionGates()
    {
        var q = QuestionManager.Instance.GetNextQuestion();
        int[] answers = q.GetShuffledAnswers();

        // spawn three gates at left/center/right positions
        for (int i = 0; i < 3; i++)
        {
            Vector3 spawnPos = new Vector3((i - 1) * player.laneDistance, 0, player.transform.position.z + spawnDistance);
            var go = Instantiate(gatePrefab, spawnPos, Quaternion.identity);
            var gc = go.GetComponent<GateController>();
            if (gc != null) gc.SetAnswer(answers[i]);
        }

        UIManager.Instance.ShowQuestion(q.questionText, q.correctAnswer);
        Analytics.LogEvent("SpawnQuestion", $"question={q.questionText};correct={q.correctAnswer};difficulty={QuestionManager.Instance.difficultyLevel}");
    }
}
