using UnityEngine;
using TMPro;

public class GateController : MonoBehaviour
{
    public int answerValue;
    public TextMeshPro answerText; // world-space text mesh for the gate
    public bool used = false;

    void Start()
    {
        if (answerText == null)
        {
            answerText = GetComponentInChildren<TextMeshPro>();
        }
    }

    public void SetAnswer(int val)
    {
        answerValue = val;
        if (answerText != null) answerText.text = val.ToString();
    }

    void OnTriggerEnter(Collider other)
    {
        if (used) return;
        if (other.CompareTag("Player"))
        {
            used = true;
            GameManager.Instance.OnPlayerPassedGate(this);
            // simple cleanup - deactivate (pooling can be implemented later)
            gameObject.SetActive(false);
        }
    }
}
