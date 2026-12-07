using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor.UIElements;
using UnityEditor.Experimental.GraphView;
using UnityEngine.UIElements;
using UnityEditor.UI;

namespace EG.DialogEditor
{
    public class DecisionNode : BaseNode
    {
        public List<string> Options { get; private set; } = new List<string>();
        public override string DefaultNodeName { get; protected set; } = "DecisionNode";
        
        public DecisionNode(Rect nodeRectIn) : base(nodeRectIn)
        { }

        public DecisionNode(Rect nodeRectIn, List<string> optionsIn) : base(nodeRectIn)
        { Options = optionsIn ?? new List<string>(); }

        public override void CreateFields()
        {
            
        }

        public override void CreatePorts()
        {
            AddInputPort("Input", typeof(BaseNode), Port.Capacity.Multi);
            AddChoicePort();

            var addChoiceButton = new Button(() => AddChoicePort()) { text = "+ Choice" };
            addChoiceButton.style.backgroundColor = new Color(0.3f, 0.5f, 0.3f);
            addChoiceButton.style.color = Color.lightGray;
            addChoiceButton.style.unityFontStyleAndWeight = FontStyle.Bold;

            titleButtonContainer.Add(addChoiceButton);
        }

        public void AddChoicePort(string overriddenName = null)
        {
            var output = GetPortInstance(Direction.Output, typeof(BaseNode));

            var oldLabel = output.contentContainer.Q<Label>("type");
            if (oldLabel != null) output.contentContainer.Remove(oldLabel);

            int index = outputContainer.Query<Port>().ToList().Count;
            var choiceName = string.IsNullOrEmpty(overriddenName) ? $"Choice {index + 1}" : overriddenName;

            var choiceField = new TextField { value = choiceName, name = "choiceField" };
            choiceField.RegisterValueChangedCallback(value =>
            {
                output.portName = value.newValue;
                Options.Add(value.newValue);
            });
            output.contentContainer.Add(choiceField);

            #region Delete Button
            var deleteButton = new Button(() => RemovePort(output) ) { text = "X" };
            deleteButton.style.backgroundColor = new Color(0.5f, 0.3f, 0.3f);
            deleteButton.style.color = Color.lightGray;
            deleteButton.style.unityFontStyleAndWeight = FontStyle.Bold;

            output.contentContainer.Add(deleteButton);
            #endregion

            outputContainer.Add(output);
            RefreshExpandedState();
            RefreshPorts();
        }

        private void RemovePort(Port port)
        {
            // Remove the corresponding option from the Options list
            Options.Remove(port.portName);

            // Port removal logic
            outputContainer.Remove(port);
            RefreshExpandedState();
            RefreshPorts();
        }

    }
}
