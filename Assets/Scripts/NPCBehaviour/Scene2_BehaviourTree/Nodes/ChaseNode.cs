using UnityEngine;

[CreateAssetMenu(menuName = "AI/Action/Chase")]
public class ChaseNode : BaseNode
{
    public float chaseSpeed = 6f;
    public string runAnimationName = "Run";

    public override NodeInstance CreateInstance()
    {
        return new ChaseNodeInstance(this);
    }
}