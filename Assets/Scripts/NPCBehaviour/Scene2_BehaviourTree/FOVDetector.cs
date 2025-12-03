using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class FOVDetector : MonoBehaviour
{
    [Header("FOV Settings")]
    [Range(0, 360)][SerializeField] private float detectionAngle = 60f;
    [SerializeField] private float detectionRadius = 10f;
    [SerializeField] private LayerMask detectionLayers;
    [SerializeField] private float detectionCooldown = 0.2f;

    [HideInInspector] public UnityEvent<Transform> PlayerDetected;

    private Transform detectedTransform;
    private IDetectionStrategy _detectionStrategy;
    private Coroutine detectionCoroutine;

    private void Awake()
    {
        // Default strategy is line of sight
        _detectionStrategy = new LineOfSightDetectionStrategy(detectionRadius, detectionLayers);
    }

    private void OnEnable()
    {
        detectionCoroutine = StartCoroutine(CheckForTransform());
    }

    private void OnDisable()
    {
        if (detectionCoroutine != null)
            StopCoroutine(detectionCoroutine);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.aliceBlue;

        // Draw the detection radius sphere
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        // Draw the FOV cone
        Vector3 forward = transform.forward;
        Quaternion leftRayRotation = Quaternion.Euler(0, -detectionAngle / 2f, 0);
        Quaternion rightRayRotation = Quaternion.Euler(0, detectionAngle / 2f, 0);

        Vector3 leftRayDirection = leftRayRotation * forward * detectionRadius;
        Vector3 rightRayDirection = rightRayRotation * forward * detectionRadius;

        Gizmos.color = Color.magenta;
        Gizmos.DrawLine(transform.position, transform.position + leftRayDirection);
        Gizmos.DrawLine(transform.position, transform.position + rightRayDirection);
    }

    private IEnumerator CheckForTransform()
    {
        while (true)
        {
            // OverlapSphere to get potential targets
            Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius, detectionLayers);
            Transform currentDetectedTransform = null;

            foreach (var hit in hits)
            {
                Vector3 directionToTarget = (hit.transform.position - transform.position).normalized;
                float angleToTarget = Vector3.Angle(transform.forward, directionToTarget);

                if (angleToTarget <= detectionAngle / 2f && _detectionStrategy.Execute(hit.transform, transform))
                {
                    currentDetectedTransform = hit.transform;
                    break;
                }
            }

            if (currentDetectedTransform != null && detectedTransform != currentDetectedTransform)
            {
                detectedTransform = currentDetectedTransform;
                PlayerDetected.Invoke(detectedTransform);
            }
            else if (currentDetectedTransform == null && detectedTransform != null)
            {
                // Lost player
                detectedTransform = null;
                PlayerDetected.Invoke(null);
            }

            yield return new WaitForSeconds(detectionCooldown);
        }
    }

    public Transform GetDetectedTransform() => detectedTransform;

    public void SetDetectionStrategy(IDetectionStrategy strategy)
    {
        _detectionStrategy = strategy;
    }

    public float GetDetectionRadius() => detectionRadius;
    public float GetDetectionAngle() => detectionAngle;
    public LayerMask GetLayersMask() => detectionLayers;
}