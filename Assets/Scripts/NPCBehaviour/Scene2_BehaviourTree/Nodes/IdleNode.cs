using UnityEngine;

[CreateAssetMenu(menuName = "AI/Action/Idle")]
public class IdleNode : BaseNode
{
    public float minIdleTime = 2f; //Min time to idle in seconds
    public float maxIdleTime = 5f; //Max time to idle in seconds
    public string animationName = "Idle"; // name of animation to play while idling

    [Header("Behavior Flags")]
    public bool canPatrol = true;
    public bool canDetectPlayer = true;

    public override NodeInstance CreateInstance()
    {
        return new IdleNodeInstance(this);
    }
}
