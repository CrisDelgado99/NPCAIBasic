using UnityEngine;

public class BehaviorTreeRunner : MonoBehaviour
{
    [SerializeField] private BaseNode rootNode;
    private NodeInstance rootInstance;
    private AIContext context;

    private void Awake()
    {
        IAINpc npc = GetComponent<IAINpc>();
        if (npc == null)
        {
            Debug.LogError("No IAINpc found on " + gameObject.name);
            return;
        }

        context = new AIContext(npc);

        rootInstance = rootNode.CreateInstance();
    }

    private void Update()
    {
        rootInstance.Run(context);
    }
}
