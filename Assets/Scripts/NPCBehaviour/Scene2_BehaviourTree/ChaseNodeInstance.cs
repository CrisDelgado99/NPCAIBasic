using UnityEngine;
using UnityEngine.AI;

public class ChaseNodeInstance : NodeInstance
{
    private readonly ChaseNode node;
    private bool started = false; // first-tick flag

    public ChaseNodeInstance(BaseNode node) : base(node)
    {
        this.node = node as ChaseNode;
    }

    public override NodeState Run(AIContext context)
    {
        var agent = context.agent;

        // Safety check
        if (agent == null || !agent.enabled || !agent.isOnNavMesh)
            return NodeState.Running;

        if (context.playerTransform == null)
        {
            started = false;
            return NodeState.Failure; // no player, can't chase
        }

        // Play animation and set speed only once
        if (!started)
        {
            agent.speed = node.chaseSpeed;
            context.animator.Play(node.runAnimationName);
            started = true;
            Debug.Log("Chase: Playing animation " + node.runAnimationName + " with speed " + node.chaseSpeed);
        }

        // Check if player is within attack range first
        float distanceToPlayer = Vector3.Distance(context.transform.position, context.playerTransform.position);
        if (distanceToPlayer <= context.attackRange)
        {
            Debug.Log("Chase: Player within attack range (" + distanceToPlayer + " <= " + context.attackRange + ")");
            started = false; // reset for next tick
            return NodeState.Failure; // Stop chase, selector can switch to attack node
        }

        // Move towards the player
        agent.SetDestination(context.playerTransform.position);
        Debug.Log("Chase: Setting destination to " + context.playerTransform.position);

        return NodeState.Running;
    }

    public override void Reset()
    {
        started = false;
    }
}