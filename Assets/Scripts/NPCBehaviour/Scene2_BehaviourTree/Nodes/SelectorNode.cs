using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "AI/Composite/Selector")]
public class SelectorNode : BaseNode
{
    public List<BaseNode> childNodes = new();

    public override NodeInstance CreateInstance()
    {
        return new SelectorNodeInstance(this, childNodes);
    }
}