using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace EG.DialogEditor
{
    public class CheckpointNode : BaseNode
    {

        public override string DefaultNodeName { get; protected set; } = "CheckpointNode";

        public CheckpointNode(Rect nodeRectIn) : base(nodeRectIn)
        { 
            titleContainer.AddToClassList("checkpoint-node-title");
            CreatePorts();
        }


        public override void CreatePorts()
        {
            AddInputPort("Input", typeof(BaseNode), Port.Capacity.Multi);

            AddOutputPort("Next", typeof(BaseNode), Port.Capacity.Single);
        }
    }
}
