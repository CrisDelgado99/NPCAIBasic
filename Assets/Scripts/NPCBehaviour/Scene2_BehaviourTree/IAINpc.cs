using UnityEngine;
using UnityEngine.AI;

public interface IAINpc
{
    GameObject GetOwner();
    Animator GetAnimator();
    NavMeshAgent GetAgent();
    float GetAttackRange();
    FOVDetector GetFovDetector();
}