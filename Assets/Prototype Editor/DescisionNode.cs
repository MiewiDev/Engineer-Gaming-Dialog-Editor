using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

public class PrototypeDescisionNode : PrototypeNode
{
    private List<string> choices = new List<string>();
    public List<string> Choices() => choices;

    protected override string nodeTitle() => "DecisionNode";

    public PrototypeDescisionNode(Vector2 positionIn, PrototypeGraphView graphViewIn) 
    : base(positionIn, graphViewIn)
    {

    }

    public override void CreatePorts()
    {
        AddInputPort("Input", typeof(PrototypeNode), Port.Capacity.Multi);

        AddChoicePort();
        var addChoiceButton = new Button(() => AddChoicePort()) { text = "+ Choice" };
        titleButtonContainer.Add(addChoiceButton);
    }

    public void AddChoicePort(string overriddenName = null)
    {
        var output = GetPortInstance(Direction.Output,typeof(PrototypeNode));

        // Standard-Label entfernen, eigenes editierbares Feld einsetzen
        var oldLabel = output.contentContainer.Q<Label>("type");
        if (oldLabel != null) output.contentContainer.Remove(oldLabel);

        int index = outputContainer.Query<Port>().ToList().Count;
        var choiceName = string.IsNullOrEmpty(overriddenName) ? $"Choice {index + 1}" : overriddenName;
        output.portName = choiceName;
        choices.Add(choiceName);

        var choiceField = new TextField { value = choiceName };
        choiceField.RegisterValueChangedCallback(value =>
        {
            output.portName = value.newValue;
            choices.Add(value.newValue);
            choiceField.style.minWidth = 80;
        });
        output.contentContainer.Add(choiceField);

        var deleteButton = new Button(() => RemovePort(output)) { text = "X" };
        output.contentContainer.Add(deleteButton);

        outputPorts.Add(output);
        outputContainer.Add(output);
        RefreshExpandedState();
        RefreshPorts();
    }

    private void RemovePort(Port port)
    {
        int index = choices.FindIndex(0,choice => port.portName == choice);
        choices.RemoveAt(index);

        outputContainer.Remove(port);
        RefreshPorts();
        RefreshExpandedState();
    }


}
