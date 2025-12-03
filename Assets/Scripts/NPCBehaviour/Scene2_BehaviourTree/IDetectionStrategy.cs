using UnityEngine;

// The interface
public interface IDetectionStrategy
{
    bool Execute(Transform target, Transform detector);
}

// A simple Line of Sight implementation
public class LineOfSightDetectionStrategy : IDetectionStrategy
{
    private float maxDistance;
    private LayerMask obstacleMask;

    public LineOfSightDetectionStrategy(float maxDistance, LayerMask obstacleMask)
    {
        this.maxDistance = maxDistance;
        this.obstacleMask = obstacleMask;
    }

    public bool Execute(Transform target, Transform detector)
    {
        Vector3 direction = (target.position - detector.position).normalized;
        float distance = Vector3.Distance(detector.position, target.position);

        if (distance > maxDistance)
            return false;

        // Raycast to check for obstacles
        if (Physics.Raycast(detector.position, direction, out RaycastHit hit, maxDistance, obstacleMask))
        {
            // Only detect if the first hit is the target
            return hit.transform == target;
        }

        // Nothing hit, cannot see target
        return false;
    }
}