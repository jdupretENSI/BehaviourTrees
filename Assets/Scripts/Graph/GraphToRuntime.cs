using System.Linq;
using Graph;
using Nodes;
using Unity.GraphToolkit.Editor;
using Unity.VisualScripting;
using Sequence = Graph.Sequence;

internal class GraphToRuntime : Unity.GraphToolkit.Editor.Graph
{
    public IGraphData CreateData()
    {
        throw new System.NotImplementedException();
    }
    
    // Concept - Add to BehaviourTreeGraph.cs
    public NodeRoot BuildRuntimeTree(Blackboard blackboard)
    {
        // 1. Find the visual Root node
        Root visualRootNode = GetNodes().OfType<Root>().FirstOrDefault();
        
        // 2. Create the runtime NodeRoot
        NodeRoot runtimeRoot = new NodeRoot();
        
        // 3. Recursively build from the Root's connected child
        if (visualRootNode != null)
        {
            IPort rootOutputPort = visualRootNode.GetOutputPorts().FirstOrDefault();
            if (rootOutputPort?.firstConnectedPort != null)
            {
                Node visualChildNode = rootOutputPort.firstConnectedPort.GetNode() as Node;
                NodeBase runtimeFirstChild = BuildRuntimeNodeRecursive(visualChildNode, blackboard);
                runtimeRoot.SetChild(runtimeFirstChild);
            }
        }
        
        return runtimeRoot;
    }

    private NodeBase BuildRuntimeNodeRecursive(Node visualNode, Blackboard blackboard)
    {
        // Map visual node type to runtime node type
        if (visualNode is Sequence)
        {
            NodeSequence runtimeSeq = new NodeSequence();
            // Find all connected child visual nodes and recursively build them
            // Add them to runtimeSeq using AddChild()
            return runtimeSeq;
        }
        else if (visualNode is Selector)
        {
            NodeSelector runtimeSel = new NodeSelector();
            // Similar logic for Selector
            return runtimeSel;
        }
        else if (visualNode is Leaf)
        {
            // This is the complex part - need to determine WHICH NodeLeaf subclass to create
            // Could use a string field on the visual Leaf node to decide
            NodeLeaf runtimeLeaf = new IsPlayerVisible(blackboard);
            return runtimeLeaf;
        }
        
        return null;
    }
}

