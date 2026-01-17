using System;
using Nodes;
using Unity.GraphToolkit.Editor;
using UnityEditor;
using UnityEngine;

namespace UnityGraphToolkit
{

    [Graph(AssetExtension)]
    [Serializable]
    internal class MySimpleGraph : Graph
    {
        public const string AssetExtension = "simpleg";

        [MenuItem("Assets/Create/Graph Toolkit Samples/Simple Graph", false)]
        private static void CreateAssetFile()
        {
            GraphDatabase.PromptInProjectBrowserToCreateNewAsset<MySimpleGraph>();
        }
    }
    
    [Serializable]
    internal class Root : Node
    {
        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            context.AddOutputPort<NodeReturnType>("Tree Entry").Build();
        }

    }


    [Serializable]
    internal class Sequence : Node
    {
        private const string k_InputCountName = "Parents";
        private const string k_OutputCountName = "Children";

        protected override void OnDefineOptions(IOptionDefinitionContext context)
        {
            //Inputs
            context.AddOption<int>(k_InputCountName)
                .WithDisplayName(k_InputCountName)
                .WithDefaultValue(1)
                .Delayed();
            
            // Outputs
            context.AddOption<int>(k_OutputCountName)
                .WithDisplayName(k_OutputCountName)
                .WithDefaultValue(2)
                .Delayed();
        }

        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            var portCountOption = GetNodeOptionByName(k_InputCountName);
            portCountOption.TryGetValue(out int portCount);
            for (int i = 0; i < portCount; i++)
            {
                context.AddInputPort<NodeReturnType>($"Parent {i}").Build();
            }
            
            var outputCountOption = GetNodeOptionByName(k_OutputCountName);
            outputCountOption.TryGetValue(out int outputCount);
            for (int i = 0; i < outputCount; i++)
            {
                context.AddOutputPort<NodeReturnType>($"Child {i}").Build();
            }
            
        }
    }

    [Serializable]
    internal class Selector : Node
    {
        private const string k_InputCountName = "Parents";
        private const string k_OutputCountName = "Children";

        protected override void OnDefineOptions(IOptionDefinitionContext context)
        {
            //Inputs
            context.AddOption<int>(k_InputCountName)
                .WithDisplayName(k_InputCountName)
                .WithDefaultValue(1)
                .Delayed();
            
            // Outputs
            context.AddOption<int>(k_OutputCountName)
                .WithDisplayName(k_OutputCountName)
                .WithDefaultValue(2)
                .Delayed();
        }

        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            var portCountOption = GetNodeOptionByName(k_InputCountName);
            portCountOption.TryGetValue(out int portCount);
            for (int i = 0; i < portCount; i++)
            {
                context.AddInputPort<NodeReturnType>($"Parent {i}").Build();
            }
            
            var outputCountOption = GetNodeOptionByName(k_OutputCountName);
            outputCountOption.TryGetValue(out int outputCount);
            for (int i = 0; i < outputCount; i++)
            {
                context.AddOutputPort<NodeReturnType>($"Child {i}").Build();
            }

        }

    }
    
    [Serializable]
    internal class Leaf : Node
    {
        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            context.AddInputPort<NodeReturnType>("Parent").Build();
        }
    }
}