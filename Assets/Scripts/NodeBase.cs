using UnityEngine;

// A Node tree consists of a Root, Control Nodes and Leafs


/// <summary>
/// 3 Return types of the tree
/// </summary>
public enum LeafReturnType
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
    public abstract void Execute();
}
/// <summary>
/// The root just exits as a Reference to the tree
/// Could also be used for debug
/// </summary>
public class NodeRoot : NodeBase
{
    //I would make a lookup table when making a tree
    // R -> C  -> C -> L
    //              -> L
    //         -> C -> L
    //              -> L

    public override void Execute()
    {
        throw new System.NotImplementedException();
    }
}
/// <summary>
/// These Nodes Act as Intermediaries in the Tree
/// You can visualise them as Logic Gates
/// Going down the tree the Controls lead to a Leaf
/// Upwards it leads to the root
/// From bottom to top the root awaits a Return type
/// </summary>
public class NodeControl : NodeBase
{
    public override void Execute()
    {
        throw new System.NotImplementedException();
    }
}
/// <summary>
/// There are 2 types of leaves
/// One that Returns a condition
/// One that executes an Action
/// Both return either Success, Failure or Running
/// </summary>
public class NodeLeaf : NodeBase
{
    public override void Execute()
    {
        throw new System.NotImplementedException();
    }
}
