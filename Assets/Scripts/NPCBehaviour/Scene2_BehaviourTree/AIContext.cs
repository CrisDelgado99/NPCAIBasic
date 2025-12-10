using UnityEngine;
using UnityEngine.AI;

public class AIContext
{
    public GameObject owner;
    public Transform transform;
    public Animator animator;
    public NavMeshAgent agent;
    public float attackRange;

    public FOVDetector fovDetector;
    public Transform playerTransform;
    public Transform lastGreetedNpc;
    public bool shouldGreet = false;

    public AIContext(IAINpc npc)
    {
        owner = npc.GetOwner();
        transform = owner.transform;
        animator = npc.GetAnimator();
        agent = npc.GetAgent();
        attackRange = npc.GetAttackRange();
        fovDetector = npc.GetFovDetector();
    }
}

