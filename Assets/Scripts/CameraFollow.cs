using UnityEngine;

/// <summary>Orbit camera with vertical limits and optional obstruction handling.</summary>
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 2f, -4f);
    [Min(0f)] public float sensitivity = 2f;
    public float minYAngle = -35f;
    public float maxYAngle = 60f;
    [Min(0f)] public float obstacleRadius = 0.15f;
    public LayerMask obstacleLayers = ~0;

    private float yaw;
    private float pitch;
    private bool cursorLocked = true;

    private void Start()
    {
        yaw = transform.eulerAngles.y;
        SetCursorLocked(true);
    }

    private void OnDisable()
    {
        if (Application.isPlaying) SetCursorLocked(false);
    }

    private void LateUpdate()
    {
        if (target == null) return;

        if (GameInput.CancelPressed) SetCursorLocked(!cursorLocked);
        if (cursorLocked)
        {
            Vector2 look = GameInput.Look * sensitivity;
            yaw += look.x;
            pitch = Mathf.Clamp(pitch - look.y, minYAngle, maxYAngle);
        }

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 pivot = target.position + Vector3.up * offset.y;
        Vector3 desired = pivot + rotation * new Vector3(offset.x, 0f, offset.z);
        Vector3 ray = desired - pivot;
        float distance = ray.magnitude;

        if (distance > 0.01f && Physics.SphereCast(pivot, obstacleRadius, ray / distance,
                out RaycastHit hit, distance, obstacleLayers, QueryTriggerInteraction.Ignore))
            desired = pivot + ray.normalized * Mathf.Max(0.1f, hit.distance - obstacleRadius);

        transform.position = desired;
        transform.rotation = Quaternion.LookRotation(pivot - transform.position, Vector3.up);
    }

    private void SetCursorLocked(bool locked)
    {
        cursorLocked = locked;
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
