using UnityEngine;

public class GreetNodeInstance : NodeInstance
{
    private GreetNode node;
    private float timer;
    private float animationDuration;
    private bool isStarted = false;

    public GreetNodeInstance(BaseNode node) : base(node)
    {
        this.node = node as GreetNode;
        timer = 0f;
    }

    public override NodeState Run(AIContext context)
    {
        if (!context.shouldGreet)
        {
            ResetEverything(context);
            return NodeState.Failure;
        }

        if (!isStarted)
        {
            isStarted = true;
            timer = 0f;

            context.animator.SetBool(node.animationName, true);
            animationDuration = node.animationTime;
        }

        timer += Time.deltaTime;

        if (timer >= animationDuration)
        {
            ResetEverything(context);
            return NodeState.Failure; 
        }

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
        context.lastGreetedNpc = null;
        context.shouldGreet = false;
    }
}