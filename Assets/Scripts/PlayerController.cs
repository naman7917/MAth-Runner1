using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float forwardSpeed = 8.0f;
    public float laneDistance = 2.5f; // Distance between lanes (X-axis)
    public float laneSwitchSpeed = 8f;

    [Header("Lane Info")]
    public int currentLane = 1; // 0 = left, 1 = center, 2 = right

    private Vector3 targetPosition;

    void Start()
    {
        SetTargetPosition();
    }

    void Update()
    {
        // Move player forward automatically on Z-axis
        transform.Translate(Vector3.forward * forwardSpeed * Time.deltaTime, Space.World);

        // Update target Z position every frame to keep it aligned
        targetPosition.z = transform.position.z;

        // Handle input (keyboard)
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
            ChangeLane(-1);
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
            ChangeLane(1);

        // Handle mobile swipe input
        if (Input.touchCount == 1)
        {
            Touch t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Ended)
            {
                if (t.deltaPosition.x > 50) ChangeLane(1);
                else if (t.deltaPosition.x < -50) ChangeLane(-1);
            }
        }

        // Smoothly move player between lanes
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * laneSwitchSpeed);
    }

    void ChangeLane(int dir)
    {
        currentLane = Mathf.Clamp(currentLane + dir, 0, 2);
        SetTargetPosition();
    }

    void SetTargetPosition()
    {
        // Keep forward Z value while adjusting lane X position
        float x = (currentLane - 1) * laneDistance;
        targetPosition = new Vector3(x, transform.position.y, transform.position.z);
    }
}
