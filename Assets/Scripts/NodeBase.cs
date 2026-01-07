using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


// A Node tree consists of a Root, Control Nodes and Leafs

/// <summary>
/// 3 Return types of the tree
/// </summary>
public enum NodeReturnType
{
    Success,
    Failure,
    Running
}

/// <summary>
/// This is the General wrapper to a Node.
/// Every node will have to Execute the base method
/// This execute can be just a logic check?
/// </summary>
public abstract class NodeBase
{ 
    public abstract NodeReturnType Execute();
}

/// <summary>
/// The root just exits as a Reference to the tree
/// Could also be used for debug
/// </summary>
public class NodeRoot : NodeBase
{
    private NodeBase _child;  // Only one child
    
    public override NodeReturnType Execute()
    {
        // Simply delegate to child
        return _child?.Execute() ?? NodeReturnType.Failure;
    }
    
    // Special root-only methods
    public void SetChild(NodeBase child) { _child = child; }
}

/// <summary>
/// These Nodes Act as Intermediaries in the Tree
/// You can visualise them as Logic Gates
/// Going down the tree the Controls lead to a Leaf
/// Upwards it leads to the root
/// From bottom to top the root awaits a Return type
/// </summary>
public abstract class NodeControl : NodeBase
{
    protected List<NodeBase> _childNodes;
    public abstract override NodeReturnType Execute();

    public void AddChild(NodeBase child)
    {
        _childNodes ??= new List<NodeBase>();

        _childNodes.Add(child);
    }
}

/// <summary>
/// Sequence Node are like AND Gates, meaning all the child nodes of this one MUST return success for it to return
/// Success as well. Any Failure will return a Failure.
/// </summary>
public class NodeSequence : NodeControl
{
    public override NodeReturnType Execute()
    {
        foreach (var child in _childNodes )
        {
            switch (child.Execute())
            {
                case NodeReturnType.Failure:
                    return NodeReturnType.Failure;
                case NodeReturnType.Running:
                    return NodeReturnType.Running;
            }
        }
        return NodeReturnType.Success;
    }
}

/// <summary>
/// Selector nodes act as OR Gates, so as long as 1 of its children returns true then it will as well
/// </summary>
public class NodeSelector : NodeControl
{
    public override NodeReturnType Execute()
    {
        foreach (var child in _childNodes )
        {
            switch (child.Execute())
            {
                case NodeReturnType.Success:
                    return NodeReturnType.Success;
                case NodeReturnType.Running:
                    return NodeReturnType.Running;
            }
        }
        return NodeReturnType.Failure;
    }
}

/// <summary>
/// There are 2 types of leaves
/// One that Returns a condition
/// One that executes an Action
/// Both return either Success, Failure or Running
/// </summary>
public abstract class NodeLeaf : NodeBase
{
    private NodeReturnType _returnType;
}

/// <summary>
/// Blackboards are key value pairs of information commonly accessible throughout the tree.
/// </summary>
public class Blackboard
{ }

// Leafs do whatever job they need to do and will return the type they managed to achieve
#region Leaf Methods
public class IsPlayerVisible : NodeLeaf
{
    public override NodeReturnType Execute()
    {
        Debug.Log("IsPlayerVisible");
        return NodeReturnType.Failure;
    }
}

public class Chase : NodeLeaf
{

    public override NodeReturnType Execute()
    {
        Debug.Log("Chase");
        return NodeReturnType.Failure;
    }
}

public class Patrol : NodeLeaf
{
    public override NodeReturnType Execute()
    {
        
        
        return NodeReturnType.Success;
    }
}
#endregion