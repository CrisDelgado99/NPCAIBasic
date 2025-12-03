using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "AI/Action/Greet")]
public class GreetNode : BaseNode
{
    public string animationName = "isGreeting"; // name of animation to play while idling
    public float animationTime = 2f; // duration of the greeting animation

    public override NodeInstance CreateInstance()
    {
        return new GreetNodeInstance(this);
    }
}
