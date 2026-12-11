using System;
using System.Collections.Generic;
using Unity.VisualScripting.YamlDotNet.Core.Tokens;
using UnityEditor.Experimental.GraphView;
using UnityEditor.UI;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace EG.DialogEditor
{
    public class DecisionNode : BaseNode
    {
        public List<string> Options { get; private set; } = new List<string>();
        public override string DefaultNodeName { get; protected set; } = "DecisionNode";

        public DecisionNode(Rect nodeRectIn, List<string> optionsIn) : base(nodeRectIn)
        {
            Options = optionsIn;
           if(optionsIn != null)  foreach (var option in optionsIn)
            { AddChoicePort(option); }

            CreatePorts();
        }

        public override void CreateFields()
        {
            
        }

        public override void CreatePorts()
        {
            AddInputPort("Input", typeof(BaseNode), Port.Capacity.Multi);
            AddChoicePort();

            if (Options != null) 
            {
                foreach(var option in Options)
                { AddChoicePort(option); }
            }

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

            string choiceName = $"Choice {index + 1}";
            if (overriddenName != null) 
            { choiceName = overriddenName; }

            var choiceField = new TextField { value = choiceName, name = choiceName };
            //choiceField.style;

            //Options.Add(choiceName);

            choiceField.RegisterValueChangedCallback(value =>
            {
                int i = Options.FindIndex(x => x == output.portName);
                output.portName = value.newValue;
                Options[i] = value.newValue;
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
