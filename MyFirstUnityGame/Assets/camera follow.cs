using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;       // Player
    public Vector3 offset;         // Distance from player
    public float smoothSpeed = 5f; // How smooth the movement is

    void LateUpdate()
    {
        Vector3 desiredPosition = target.position + offset;
        Vector3 smoothedPosition = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );

        transform.position = smoothedPosition;
        transform.LookAt(target);
    }
}
