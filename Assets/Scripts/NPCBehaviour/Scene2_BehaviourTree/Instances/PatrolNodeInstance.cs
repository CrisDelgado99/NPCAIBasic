using UnityEngine;
using UnityEngine.AI;

public class PatrolNodeInstance : NodeInstance
{
    private PatrolNode node;
    private Vector3 targetPosition;
    private bool hasTarget = false;
    private bool isStarted = false;
    private NavMeshAgent agent;

    public PatrolNodeInstance(BaseNode node) : base(node)
    {
        this.node = node as PatrolNode;
    }

    public override NodeState Run(AIContext context)
    {
        agent = context.agent;

        if (agent == null || !agent.isOnNavMesh || !agent.enabled)
            return NodeState.Running;

        // --- PLAYER DETECTION ---
        if (node.canDetectPlayer && context.fovDetector != null)
        {
            Transform detected = context.fovDetector.GetDetectedTransform();

            if (detected == null)
            {
                context.lastGreetedNpc = null;
            }

            if (detected != null && detected != context.lastGreetedNpc)
            {
                context.lastGreetedNpc = detected;

                ResetEverything(context);
                context.shouldGreet = true;
                return NodeState.Failure; // Selector will move to next option
            }

        }

        if (!isStarted)
        {
            hasTarget = false;
            agent.speed = node.patrolSpeed;
            context.animator.SetBool(node.walkAnimationName, true);
            isStarted = true;
        }

        if (!hasTarget)
        {
            targetPosition = GetRandomNavMeshPoint(context.transform.position, node.minPatrolRadius, node.maxPatrolRadius);
            agent.SetDestination(targetPosition);
            hasTarget = true;
        }

        // --- REACHED TARGET ---
        float arriveThreshold = agent.stoppingDistance + 0.1f;

        if (!agent.pathPending &&
            agent.remainingDistance <= arriveThreshold &&
            agent.velocity.sqrMagnitude < 0.1f)
        {
            hasTarget = false;

            if (node.canIdle)
            {
                ResetEverything(context);
                return NodeState.Failure;
            }
        }

        return NodeState.Running;
    }

    public override void Reset()
    {
        hasTarget = false;
    }

    private void ResetEverything(AIContext context)
    {
        context.animator.SetBool(node.walkAnimationName, false);
        hasTarget = false;
        isStarted = false;
        agent.ResetPath();
    }

    private Vector3 GetRandomNavMeshPoint(Vector3 origin, float minRadius, float maxRadius)
    {
        // try up to 30 times to find a valid point. I am not using a while loop to avoid infinite loops in case of failure
        for (int i = 0; i < 30; i++)
        {
            // pick a random direction
            Vector3 randomDirection = Random.insideUnitSphere.normalized * Random.Range(minRadius, maxRadius);
            randomDirection += origin;

            if (NavMesh.SamplePosition(randomDirection, out NavMeshHit hit, 2f, NavMesh.AllAreas))
                return hit.position;
        }

        return origin; 
    }
}