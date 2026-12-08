
using UnityEngine;

public class LavaRise : MonoBehaviour
{
    [Header("Lava Settings")]
    public float initialRiseSpeed = 0.55f;
    public float acceleration = 0.006f;

    private float currentRiseSpeed;

    public float SurfaceY
    {
        get
        {
            return transform.position.y
                + transform.localScale.y / 2f;
        }
    }

    private void Awake()
    {
        currentRiseSpeed = initialRiseSpeed;
    }

    public void Rise(float deltaTime)
    {
        float distance =
            currentRiseSpeed * deltaTime
            + 0.5f * acceleration
            * deltaTime * deltaTime;

        currentRiseSpeed += acceleration * deltaTime;

        transform.position += Vector3.up * distance;
    }
}
