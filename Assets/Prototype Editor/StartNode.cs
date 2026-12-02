using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class PrototypeStartNode : PrototypeNode
{
    protected override string nodeTitle() => "StartNode";

    public PrototypeStartNode(Vector2 positionIn, PrototypeGraphView graphViewIn)
    : base(positionIn, graphViewIn)
    {

    }

    public override void CreatePorts()
    {
        AddOutputPort("Next",typeof(PrototypeNode),Port.Capacity.Single);
    }

}
