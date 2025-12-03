using UnityEngine;
using UnityEngine.AI;

public class BasicNPC : MonoBehaviour, IAINpc
{
    [SerializeField] private Animator animator;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private float attackRange = 2.5f;
    [SerializeField] private FOVDetector fovPlayerDetector;

    //Getters
    public GameObject GetOwner() => gameObject;
    public Animator GetAnimator() => animator;
    public NavMeshAgent GetAgent() => agent;
    public float GetAttackRange() => attackRange;
    public FOVDetector GetFovDetector() => fovPlayerDetector;
}