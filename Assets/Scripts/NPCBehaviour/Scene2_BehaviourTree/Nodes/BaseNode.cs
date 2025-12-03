using System.Collections.Generic;
using UnityEngine;

public abstract class BaseNode : ScriptableObject
{
    // Children are shared by composites
    public List<BaseNode> children = new List<BaseNode>();

    // RUNTIME CREATION
    // Each ScriptableObject node must be able to create its own instance
    public abstract NodeInstance CreateInstance();
}
