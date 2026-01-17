using Nodes;
using UnityEngine;

namespace LeafMethods
{
    public class IsPlayerVisible : NodeLeaf
    {
        public IsPlayerVisible(Blackboard.Blackboard blackboard) : base(blackboard) { }

        public override NodeReturnType Execute()
        {
            Debug.Log("IsPlayerVisible");
            return NodeReturnType.Failure;
        }
    }
}