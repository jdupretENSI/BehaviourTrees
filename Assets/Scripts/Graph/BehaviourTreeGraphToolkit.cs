using System;
using Nodes;
using Unity.GraphToolkit.Editor;
using UnityEditor;
using UnityEngine;

namespace Graph
{
    /// <summary>
    /// This basic implementation creates the core structure for your graph tool.
    /// The AssetExtension constant defines the file format Unity will use when saving your graph assets.
    /// </summary>
    [Graph(AssetExtension)]
    [Serializable]
    internal class BehaviourTreeGraph : Unity.GraphToolkit.Editor.Graph
    {
        public const string AssetExtension = "simpleg";

        /// <summary>
        /// Allows you to create a new graph asset directly from the Unity Editor's menu. 
        /// </summary>
        [MenuItem("Assets/Create/Graph Toolkit Samples/Behaviour Tree", false)]
        private static void CreateAssetFile()
        {
            GraphDatabase.PromptInProjectBrowserToCreateNewAsset<BehaviourTreeGraph>();
        }

        public override void OnGraphChanged(GraphLogger graphLogger)
        {
            foreach (INode node in GetNodes())
            {
                Debug.Log(node.GetOutputPorts());
            }
        }
    }

    /// <summary>
    ///  Because you defined the node in the same assembly as the graph,
    /// it's automatically registered and added to the graph item library which makes it discoverable in the search window.
    /// </summary>
    [Serializable]
    internal class Leaf : Node
    {
        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            context.AddInputPort<NodeBase>("Input").WithDisplayName("Parent").Build();
        }
        protected override void OnDefineOptions(IOptionDefinitionContext context)
        {
            context.AddOption<String>("").WithDisplayName("Leaf Name").Build();
        }
    }

    [Serializable]
    internal class Sequence : Node
    {
        private const string k_ChildrenCountName = "Children";
        private const string k_ParentsCountName = "Parents";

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
    internal class Selector : Node
    {
        private const string k_ChildrenCountName = "Children";
        private const string k_ParentsCountName = "Parents";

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
    internal class Inverter : Node
    {
        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            context.AddInputPort<NodeBase>("Input").WithDisplayName("Out").Build();
            
            context.AddOutputPort<NodeBase>("Output").WithDisplayName("In").Build();
        }

    }
    [Serializable]
    internal class Timer : Node
    {
        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            context.AddInputPort<NodeBase>("Input").Build();
            
            context.AddOutputPort<NodeBase>("Output").Build();
        }

    }


    [Serializable]
    internal class Root : Node
    {
        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            context.AddOutputPort<NodeBase>("Output").WithDisplayName("Child")
                .WithConnectorUI(PortConnectorUI.Arrowhead).Build();
        }

        protected override void OnDefineOptions(IOptionDefinitionContext context)
        {
            context.AddOption<String>("").WithDisplayName("Tree Name").Delayed();
        }
    }
}