
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 7.5f;
    public float jumpHeight = 2.6f;
    public float gravity = -22f;

    [Header("References")]
    public Transform cameraTransform;

    private CharacterController controller;

    private float verticalVelocity = 0f;
    private bool grounded = false;

    private Transform currentPlatform;

    private Transform detectedPlatform;

    private Vector3 platformLocalPosition;

    private Vector3 airMomentum;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        if (dt <= 0f)
            return;

        bool wasGrounded = grounded;

        Vector3 platformMovement = Vector3.zero;

        if (wasGrounded && currentPlatform != null)
        {
            Vector3 newWorldPosition =
                currentPlatform.TransformPoint(
                    platformLocalPosition
                );

            platformMovement =
                newWorldPosition - transform.position;

            platformMovement.y = 0f;
        }

        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.W))
            vertical += 1f;

        if (Input.GetKey(KeyCode.S))
            vertical -= 1f;

        if (Input.GetKey(KeyCode.D))
            horizontal += 1f;

        if (Input.GetKey(KeyCode.A))
            horizontal -= 1f;

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection =
            forward * vertical + right * horizontal;

        moveDirection =
            Vector3.ClampMagnitude(moveDirection, 1f);

        if (wasGrounded)
        {
            airMomentum = Vector3.zero;

            if (verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                verticalVelocity = Mathf.Sqrt(
                    jumpHeight * -2f * gravity
                );
            }
        }

        verticalVelocity += gravity * dt;

        Vector3 movement =
            moveDirection * moveSpeed * dt;

        if (wasGrounded)
        {
            movement += platformMovement;
        }
        else
        {
            movement += airMomentum * dt;
        }

        movement.y = verticalVelocity * dt;

        detectedPlatform = null;

        CollisionFlags collisions =
            controller.Move(movement);

        grounded =
            (collisions & CollisionFlags.Below) != 0
            && verticalVelocity <= 0f;

        if (grounded)
        {
            verticalVelocity = -2f;
            airMomentum = Vector3.zero;

            currentPlatform = detectedPlatform;

            if (currentPlatform == null)
            {
                RaycastHit hit;

                if (Physics.Raycast(
                    transform.position + Vector3.up * 0.15f,
                    Vector3.down,
                    out hit,
                    0.35f,
                    Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore))
                {
                    if (hit.collider != controller)
                    {
                        currentPlatform = hit.transform;
                    }
                }
            }

            if (currentPlatform != null)
            {
                platformLocalPosition =
                    currentPlatform.InverseTransformPoint(
                        transform.position
                    );
            }
        }
        else
        {
            if (wasGrounded)
            {
                airMomentum = platformMovement / dt;
            }

            currentPlatform = null;
        }

        if ((collisions & CollisionFlags.Above) != 0
            && verticalVelocity > 0f)
        {
            verticalVelocity = 0f;
        }
    }

    private void OnControllerColliderHit(
        ControllerColliderHit hit)
    {
        if (hit.normal.y > 0.5f
            && verticalVelocity <= 0f)
        {
            detectedPlatform = hit.collider.transform;
        }
    }
}
