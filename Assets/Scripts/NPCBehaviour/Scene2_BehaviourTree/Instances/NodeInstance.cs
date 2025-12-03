using UnityEngine;

public enum NodeState { Running, Success, Failure }
public abstract class NodeInstance 
{
    public BaseNode node;     // The blueprint
    public NodeState state;   // Current runtime state

    public NodeInstance(BaseNode node)
    {
        this.node = node;
        state = NodeState.Running;
    }

    public abstract NodeState Run(AIContext context);

    public virtual void Reset()
    {
        state = NodeState.Running;
    }
}
