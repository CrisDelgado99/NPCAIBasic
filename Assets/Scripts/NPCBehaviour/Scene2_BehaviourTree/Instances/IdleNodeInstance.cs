using UnityEngine;

public class IdleNodeInstance : NodeInstance
{
    private IdleNode node;
    private float timer;
    private float idleDuration;
    private bool isStarted = false;

    public IdleNodeInstance(BaseNode node) : base(node) 
    {
        
        this.node = node as IdleNode;
        timer = 0f;
    }

    public override NodeState Run(AIContext context)
    {
        // Start animation just once
        if (!isStarted)
        {
            idleDuration = Random.Range(node.minIdleTime, node.maxIdleTime);
            timer = 0f;
            context.animator.SetBool(node.animationName, true);

            isStarted = true;
        }

        timer += Time.deltaTime;

        // --- ACTIVE DETECTION ---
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

        // Timer not finished yet -> keep idling
        if (timer < idleDuration)
            return NodeState.Running;

        // Timer finished -> exit if we can patrol
        if (node.canPatrol)
        {
            ResetEverything(context);
            return NodeState.Failure;
        }

        timer = 0f;
        return NodeState.Running;
    }

    public override void Reset()
    {
        timer = 0f;
        isStarted = false;
    }

    private void ResetEverything(AIContext context)
    {
        context.animator.SetBool(node.animationName, false);
        timer = 0f;
        isStarted = false;
    }
}
