using UnityEngine;

[CreateAssetMenu(menuName = "AI/Action/Patrol")]
public class PatrolNode : BaseNode
{
    public float minPatrolRadius = 10f;
    public float maxPatrolRadius = 20f;
    public string walkAnimationName = "Walk";
    public float patrolSpeed = 3.5f;

    [Header("Behavior Flags")]
    public bool canIdle = true; 
    public bool canDetectPlayer = true;

    public override NodeInstance CreateInstance()
    {
        return new PatrolNodeInstance(this);
    }
}