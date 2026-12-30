using UnityEngine;

public class CameraTracking : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothing = 5f;
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private float maxCameraSmoothingRange = 30f;
    [SerializeField] private Vector3 offset;
    [SerializeField] private float maxVerticalRotation = 30f;
    [SerializeField] private float targetMaxSpeed = 600f;
    private Rigidbody targetRigidbody;
    private Vector3 currentVelocity;

    void FixedUpdate()
    {
        FollowTargetTransform();
    }
    
    void Update()
    {
        RotateCamera();
    }

    void FollowTargetTransform()
    {
        if (target == null) return;

        Vector3 targetPos = target.position + offset;
        float distanceToTarget = Vector3.Distance(transform.position, targetPos);

        float currentSmoothing = smoothing;
        if (target.TryGetComponent(out Rigidbody rb))
        {
            float speedPercent = 1f - (rb.linearVelocity.magnitude / targetMaxSpeed);
            currentSmoothing *= speedPercent;
        }
        currentSmoothing = Mathf.Clamp(currentSmoothing, 0.005f, smoothing);

        if (distanceToTarget < maxCameraSmoothingRange)
        {
            Vector3 interpolatedPos = Vector3.SmoothDamp(transform.position, targetPos, ref currentVelocity, currentSmoothing);
            transform.position = interpolatedPos;
        }
        else
        {
            transform.position = targetPos;
        }
    }

    void RotateCamera()
    {
        if (target == null) return;

        float rotationX = target.eulerAngles.x;
        rotationX = (rotationX > 180f) ? rotationX - 360f : rotationX;
        rotationX = Mathf.Clamp(rotationX, -maxVerticalRotation, maxVerticalRotation);
        Quaternion targetRotation = Quaternion.Euler(rotationX, target.eulerAngles.y, 0f);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
    }
}
