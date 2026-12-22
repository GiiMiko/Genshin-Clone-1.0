using UnityEngine;

/// <summary>Camera-relative third-person movement, sprinting and one-pass CharacterController gravity.</summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Min(0f)] public float moveSpeed = 5f;
    [Min(0f)] public float sprintSpeed = 8f;
    [Min(0f)] public float acceleration = 18f;
    [Min(0f)] public float rotationDegreesPerSecond = 720f;
    [Min(0f)] public float jumpHeight = 1.6f;
    public float gravity = -20f;
    public Transform cameraTransform;

    private CharacterController controller;
    private Vector3 planarVelocity;
    private float verticalVelocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        Vector2 input = GameInput.Move;
        Vector3 desiredDirection = new Vector3(input.x, 0f, input.y);
        if (cameraTransform != null)
        {
            Vector3 forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
            Vector3 right = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
            desiredDirection = right * input.x + forward * input.y;
        }
        desiredDirection = Vector3.ClampMagnitude(desiredDirection, 1f);

        float speed = GameInput.SprintHeld ? sprintSpeed : moveSpeed;
        Vector3 targetVelocity = desiredDirection * speed;
        planarVelocity = Vector3.MoveTowards(planarVelocity, targetVelocity, acceleration * Time.deltaTime);

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
        if (controller.isGrounded && GameInput.JumpPressed)
            verticalVelocity = Mathf.Sqrt(2f * Mathf.Max(0.01f, jumpHeight) * Mathf.Abs(gravity));
        verticalVelocity += gravity * Time.deltaTime;

        controller.Move((planarVelocity + Vector3.up * verticalVelocity) * Time.deltaTime);

        if (desiredDirection.sqrMagnitude > 0.001f)
        {
            Quaternion facing = Quaternion.LookRotation(desiredDirection, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, rotationDegreesPerSecond * Time.deltaTime);
        }
    }
}
