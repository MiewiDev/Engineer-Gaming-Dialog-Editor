using UnityEditor.Experimental.GraphView;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

public class PrototypeCheckPointNode : PrototypeNode
{
    public EventObject DialogEvent { private set; get; }
    protected override string nodeTitle() => "CheckPointNode";
    public bool CloseDialogOnReach { private set; get; }

    public PrototypeCheckPointNode(Vector2 positionIn, PrototypeGraphView graphViewIn) 
    : base(positionIn, graphViewIn)
    {

    }

    public override void CreateFields()
    {
        var objectField = new ObjectField()
        {
            objectType = typeof(EventObject),
            value = DialogEvent
        };

        objectField.RegisterValueChangedCallback(value =>
        { DialogEvent = (EventObject)value.newValue; });

        objectField.SetValueWithoutNotify(DialogEvent);
        mainContainer.Add(objectField);


        var closeDialogField = new Toggle("Close Dialog On Reach") { value = CloseDialogOnReach , };
        closeDialogField.RegisterValueChangedCallback(value => CloseDialogOnReach = value.newValue);

        closeDialogField.SetValueWithoutNotify(CloseDialogOnReach);
        mainContainer.Add(closeDialogField);
    }

    public override void CreatePorts()
    {
        AddInputPort("Input", typeof(PrototypeNode), Port.Capacity.Multi);

        AddOutputPort("Next", typeof(PrototypeNode), Port.Capacity.Single);
    }
}

