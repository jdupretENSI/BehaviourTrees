using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;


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
    protected Blackboard _blackboard;

    protected NodeLeaf(Blackboard blackboard)
    {
        _blackboard = blackboard;
    }
}

// Leafs do whatever job they need to do and will return the type they managed to achieve
#region Leaf Methods
public class IsPlayerVisible : NodeLeaf
{
    public IsPlayerVisible(Blackboard blackboard) : base(blackboard) { }

    public override NodeReturnType Execute()
    {
        Debug.Log("IsPlayerVisible");
        return NodeReturnType.Failure;
    }
}

public class Chase : NodeLeaf
{
    public Chase(Blackboard blackboard) : base(blackboard) { }

    public override NodeReturnType Execute()
    {
        Debug.Log("Chase");
        return NodeReturnType.Failure;
    }
}

public class Patrol : NodeLeaf
{
    public Patrol(Blackboard blackboard) : base(blackboard) { }
    
    public override NodeReturnType Execute()
    {
        // 1. Get the key for the data you need
        BlackboardKey waypointsKey = _blackboard.GetOrRegisterKey("Waypoints");
        BlackboardKey lastWaypointKey = _blackboard.GetOrRegisterKey("LastWaypoint");
        BlackboardKey sphereKey = _blackboard.GetOrRegisterKey("Sphere");
        BlackboardKey movingKey = _blackboard.GetOrRegisterKey("Moving");
        Transform currentWaypoint;

        
        // 2. Try to get the values from blackboard
        if (!_blackboard.TryGetValue(waypointsKey, out List<Transform> waypoints) ||
            !_blackboard.TryGetValue(movingKey, out bool moving))
            return NodeReturnType.Failure;
        
        _blackboard.TryGetValue(lastWaypointKey, out Transform lastWaypoint);
        
        if (!moving)
        {
            // Pick a random waypoint
            int waypointIndex = waypoints.FindIndex(waypoint => waypoint == lastWaypoint);
            if (waypointIndex + 1 >= waypoints.Count) waypointIndex = -1;
            
            currentWaypoint = waypoints[waypointIndex + 1];
            
            _blackboard.SetValue(movingKey, true);
            _blackboard.SetValue(lastWaypointKey, currentWaypoint);
            Debug.Log($"Patrolling to waypoint: {currentWaypoint.position}");
        }
        else
        {
            currentWaypoint = lastWaypoint;
        }
        
        if (!_blackboard.TryGetValue(sphereKey, out Transform sphereTransform)) return NodeReturnType.Failure;
        
        // Move sphere towards waypoint
        sphereTransform.position = Vector3.MoveTowards(
            sphereTransform.position, 
            currentWaypoint.position, 
            Time.deltaTime * 5f
        );

        // Check if reached waypoint
        if (!(Vector3.Distance(sphereTransform.position, currentWaypoint.position) < 0.1f)) 
            return NodeReturnType.Running;
        
        _blackboard.SetValue(movingKey, false);
        return NodeReturnType.Success;

    }
}
#endregion