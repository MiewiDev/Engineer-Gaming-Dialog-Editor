using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

public class PrototypeDialogNode : PrototypeNode
{
    public string TalkerName { private set; get; }
    public string Text { private set; get; }

    protected override string nodeTitle() => "DialogNode";

    public PrototypeDialogNode(Vector2 positionIn, PrototypeGraphView graphViewIn)
    : base(positionIn, graphViewIn)
    {

    }

    public override void CreateFields()
    {
        var nameField = new TextField("Name Field") { multiline = true , value = TalkerName};
        nameField.RegisterValueChangedCallback(value => {
            TalkerName = value.newValue;
            nameField.style.minWidth = 80;
        });
        nameField.SetValueWithoutNotify(TalkerName);
        mainContainer.Add(nameField);

        var textField = new TextField("Text Field") { multiline = true, value = Text };
        textField.RegisterValueChangedCallback(value => {
            Text = value.newValue;
            textField.style.minWidth = 80;
        });
        textField.SetValueWithoutNotify(Text);
        mainContainer.Add(textField);
    }

    public override void CreatePorts()
    {
        AddInputPort("Input",typeof(PrototypeNode),Port.Capacity.Multi);

        AddOutputPort("Next", typeof(PrototypeNode), Port.Capacity.Single);
    }
}
