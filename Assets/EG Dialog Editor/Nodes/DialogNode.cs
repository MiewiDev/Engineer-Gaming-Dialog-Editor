using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace EG.DialogEditor
{
    public class DialogNode : BaseNode
    {
        public override string DefaultNodeName { get; protected set; } = "DialogNode";

        public string TalkerName { get; private set; }
        public string Text { get; private set; }

        public DialogNode(Rect nodeRectIn, string nodeNameIn) : base(nodeRectIn, nodeNameIn)
        { }

        public DialogNode(Rect nodeRectIn, string nodeNameIn, string dialogueTextIn, string nameIn) : base(nodeRectIn, nodeNameIn)
        {
            Text = dialogueTextIn;
            TalkerName = nameIn;
        }


        public override void CreateFields()
        {
            var nameField = new TextField("Talker Name");
            nameField.value = TalkerName;
            nameField.style.minWidth = 80;

            nameField.RegisterValueChangedCallback(evt => TalkerName = evt.newValue);
            mainContainer.Add(nameField);

            var textField = new TextField("Dialogue Text");
            textField.value = Text;
            textField.style.minWidth = 80;

            textField.RegisterValueChangedCallback(evt => Text = evt.newValue);
            mainContainer.Add(textField);
        }

        public override void CreatePorts()
        {
            AddInputPort("Input", typeof(BaseNode), Port.Capacity.Multi);

            AddOutputPort("Next", typeof(BaseNode), Port.Capacity.Single);
        }

    }
}
