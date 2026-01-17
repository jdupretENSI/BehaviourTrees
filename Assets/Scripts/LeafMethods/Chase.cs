using Nodes;
using UnityEngine;

namespace LeafMethods
{
    public class Chase : NodeLeaf
    {
        public Chase(Blackboard.Blackboard blackboard) : base(blackboard) { }

        public override NodeReturnType Execute()
        {
            Debug.Log("Chase");
            return NodeReturnType.Failure;
        }
    }
}