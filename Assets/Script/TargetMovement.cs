using UnityEngine;

public class TargetMovement : MonoBehaviour
{
    public float speed = 3f;
    public float distance = 5f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        transform.position = startPos + Vector3.right * Mathf.Sin(Time.time * speed) * distance;
    }
}
