using UnityEngine;

/// <summary>
/// Orbit camera around a target object.
/// - Left mouse drag  → rotate (orbit)
/// - Scroll wheel     → zoom
/// - Middle mouse drag → pan pivot
/// </summary>
public class OrbitCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Orbit")]
    public float orbitSpeed = 300f;
    public float minVerticalAngle = -80f;
    public float maxVerticalAngle = 80f;

    [Header("Zoom")]
    public float zoomSpeed = 5f;
    public float minDistance = 0.3f;
    public float maxDistance = 10f;

    [Header("Pan")]
    public float panSpeed = 0.3f;

    // --- private state ---
    private float _yaw = 0f;
    private float _pitch = 20f;
    private float _distance = 3f;
    private Vector3 _pivotOffset = Vector3.zero;

    void Start()
    {
        if (target == null)
        {
            Debug.LogWarning("[OrbitCamera] Target not assigned. Please assign a target in the Inspector.");
            return;
        }
        _distance = Vector3.Distance(transform.position, target.position);
        _distance = Mathf.Clamp(_distance, minDistance, maxDistance);
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Orbit — Left mouse button
        if (Input.GetMouseButton(0))
        {
            _yaw   += Input.GetAxis("Mouse X") * orbitSpeed * Time.deltaTime;
            _pitch -= Input.GetAxis("Mouse Y") * orbitSpeed * Time.deltaTime;
            _pitch  = Mathf.Clamp(_pitch, minVerticalAngle, maxVerticalAngle);
        }

        // Pan — Middle mouse button
        if (Input.GetMouseButton(2))
        {
            float panX = -Input.GetAxis("Mouse X") * panSpeed;
            float panY = -Input.GetAxis("Mouse Y") * panSpeed;
            _pivotOffset += transform.right * panX + transform.up * panY;
        }

        // Zoom — Scroll wheel
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        _distance -= scroll * zoomSpeed;
        _distance  = Mathf.Clamp(_distance, minDistance, maxDistance);

        // Apply transform
        Quaternion rotation  = Quaternion.Euler(_pitch, _yaw, 0f);
        Vector3    pivotPos  = target.position + _pivotOffset;
        transform.position   = pivotPos - rotation * Vector3.forward * _distance;
        transform.LookAt(pivotPos);
    }

    /// <summary>Reset pan offset back to the gun centre.</summary>
    public void ResetPan()
    {
        _pivotOffset = Vector3.zero;
    }
}
