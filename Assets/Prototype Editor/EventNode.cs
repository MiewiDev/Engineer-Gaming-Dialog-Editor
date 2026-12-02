using UnityEditor.Experimental.GraphView;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

public class PrototypeEventNode : PrototypeNode
{
    public EventObject DialogEvent { private set; get; }
    protected override string nodeTitle() => "EventNode";
    private ObjectField objectField;

    public PrototypeEventNode(Vector2 positionIn, PrototypeGraphView graphViewIn)
    : base(positionIn, graphViewIn)
    {

    }

    public override void CreateFields()
    {
        objectField = new ObjectField()
        {
            objectType = typeof(EventObject),
            value = DialogEvent
        };

        objectField.RegisterValueChangedCallback(value =>
        { DialogEvent = (EventObject)value.newValue; });

        objectField.SetValueWithoutNotify(DialogEvent);

        mainContainer.Add(objectField);
    }

    public override void CreatePorts()
    {
        AddInputPort("Input", typeof(PrototypeNode), Port.Capacity.Multi);

        AddOutputPort("Next", typeof(PrototypeNode), Port.Capacity.Single);
    }
}
