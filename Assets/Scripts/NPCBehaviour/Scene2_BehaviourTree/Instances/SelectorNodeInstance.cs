using System.Collections.Generic;

public class SelectorNodeInstance : NodeInstance
{
    private List<NodeInstance> childInstances;
    private int currentIndex;

    public SelectorNodeInstance(BaseNode node, List<BaseNode> children) : base(node)
    {
        childInstances = new List<NodeInstance>();
        foreach (var child in children)
            childInstances.Add(child.CreateInstance());

        currentIndex = 0;
    }

    public override NodeState Run(AIContext context)
    {
        while (currentIndex < childInstances.Count)
        {
            var result = childInstances[currentIndex].Run(context);

            if (result == NodeState.Running)
                return NodeState.Running;

            if (result == NodeState.Success)
            {
                currentIndex = 0;
                return NodeState.Success;
            }

            // if failed, move to next child
            currentIndex++;
        }

        currentIndex = 0;
        return NodeState.Failure;
    }

    public override void Reset()
    {
        currentIndex = 0;
        foreach (var child in childInstances)
            child.Reset();
    }
}