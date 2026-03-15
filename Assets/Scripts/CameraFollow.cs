using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;             // Player transform để theo dõi
    public float smoothSpeed = 0.125f;   // Độ mượt khi theo dõi
    public Vector3 offset;               // Offset từ player

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;

        // Giữ nguyên trục Z của camera
        desiredPosition.z = transform.position.z;

        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;
    }
}
