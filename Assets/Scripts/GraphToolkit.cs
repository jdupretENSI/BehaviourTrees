using System;
using System.Collections.Generic;
using Nodes;
using UnityEditor;
using Unity.GraphToolkit.Editor;
using UnityEngine;

/// <summary>
/// This basic implementation creates the core structure for your graph tool.
/// The AssetExtension constant defines the file format Unity will use when saving your graph assets.
/// </summary>
[Graph(AssetExtension)]
[Serializable]
class MySimpleGraph : Graph
{
    public const string AssetExtension = "simpleg";

    /// <summary>
    /// Allows you to create a new graph asset directly from the Unity Editor's menu. 
    /// </summary>
    [MenuItem("Assets/Create/Graph Toolkit Samples/Simple Graph", false)]
    static void CreateAssetFile()
    {
        GraphDatabase.PromptInProjectBrowserToCreateNewAsset<MySimpleGraph>();
    }
}

/// <summary>
///  Because you defined the node in the same assembly as the graph,
/// it's automatically registered and added to the graph item library which makes it discoverable in the search window.
/// </summary>
[Serializable]
class Leaf : Node
{
    protected override void OnDefinePorts(IPortDefinitionContext context)
    {
        context.AddInputPort<NodeBase>("Input").WithDisplayName("Parent").Build();
    }
}

[Serializable]
class Sequence : Node
{
    const string k_ChildrenCountName = "Children";
    const string k_ParentsCountName = "Parents";

    protected override void OnDefineOptions(IOptionDefinitionContext context)
    {
        context.AddOption<int>(k_ChildrenCountName)
            .WithDisplayName(k_ChildrenCountName)
            .WithDefaultValue(2)
            .Delayed();
        
        context.AddOption<int>(k_ParentsCountName)
            .WithDisplayName(k_ParentsCountName)
            .WithDefaultValue(1)
            .Delayed();
    }


    protected override void OnDefinePorts(IPortDefinitionContext context)
    {
        INodeOption childCountOption = GetNodeOptionByName(k_ChildrenCountName);
        childCountOption.TryGetValue(out int childCount);
        for (int i = 0; i < childCount; i++)
        {
            context.AddOutputPort<NodeBase>($"{i}").WithDisplayName($"Child {i}")
                .WithConnectorUI(PortConnectorUI.Arrowhead).Build();
        }
        
        INodeOption parentsCountOption = GetNodeOptionByName(k_ParentsCountName);
        parentsCountOption.TryGetValue(out int parentCount);
        for (int i = 0; i < parentCount; i++)
        {
            context.AddInputPort<NodeBase>($"{i}").WithDisplayName($"Parent {i}").Build();
        }
    }

}

[Serializable]
class Selector : Node
{
    const string k_ChildrenCountName = "Children";
    const string k_ParentsCountName = "Parents";

    protected override void OnDefineOptions(IOptionDefinitionContext context)
    {
        context.AddOption<int>(k_ChildrenCountName)
            .WithDisplayName(k_ChildrenCountName)
            .WithDefaultValue(2)
            .Delayed();
        
        context.AddOption<int>(k_ParentsCountName)
            .WithDisplayName(k_ParentsCountName)
            .WithDefaultValue(1)
            .Delayed();
    }


    protected override void OnDefinePorts(IPortDefinitionContext context)
    {
        INodeOption childCountOption = GetNodeOptionByName(k_ChildrenCountName);
        childCountOption.TryGetValue(out int childCount);
        for (int i = 0; i < childCount; i++)
        {
            context.AddOutputPort<NodeBase>($"{i}").WithDisplayName($"Child {i}")
                .WithConnectorUI(PortConnectorUI.Arrowhead).Build();
        }
        
        INodeOption parentsCountOption = GetNodeOptionByName(k_ParentsCountName);
        parentsCountOption.TryGetValue(out int parentCount);
        for (int i = 0; i < parentCount; i++)
        {
            context.AddInputPort<NodeBase>($"{i}").WithDisplayName($"Parent {i}").Build();
        }

        foreach (IPort VARIABLE in GetOutputPorts())
        {
            Debug.Log(VARIABLE.firstConnectedPort.GetNode());
        }
    }
}


[Serializable]
class Root : Node
{
    protected override void OnDefinePorts(IPortDefinitionContext context)
    {
        context.AddOutputPort<NodeBase>("Output").WithDisplayName("Child")
            .WithConnectorUI(PortConnectorUI.Arrowhead).Build();
    }
}

