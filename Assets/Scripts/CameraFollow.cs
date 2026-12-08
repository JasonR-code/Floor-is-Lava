
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("References")]
    public Transform target;

    [Header("Camera Settings")]
    public Vector3 offset = new Vector3(0f, 6f, -9f);

    public float followSpeed = 8f;
    public float lookHeight = 0.8f;

    private void Start()
    {
        transform.position = target.position + offset;

        transform.rotation = Quaternion.LookRotation(
            Vector3.up * lookHeight - offset
        );
    }

    private void LateUpdate()
    {
        Vector3 desiredPosition =
            target.position + offset;

        float smoothing =
            1f - Mathf.Exp(
                -followSpeed * Time.deltaTime
            );

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothing
        );

        transform.rotation = Quaternion.LookRotation(
            Vector3.up * lookHeight - offset
        );
    }
}
