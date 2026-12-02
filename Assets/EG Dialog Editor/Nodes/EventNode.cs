using UnityEngine;
using UnityEditor.UIElements;
using UnityEngine.Events;
using UnityEngine.UIElements;
using UnityEditor.Experimental.GraphView;

namespace EG.DialogEditor
{
    public class EventNode : BaseNode
    {
        public override string DefaultNodeName { get; protected set; } = "EventNode";
        public EventObject DialogEvent { private set; get; }
        public ObjectField objectField { private set; get; }

        public EventNode(Rect nodeRectIn, string nodeNameIn) : base(nodeRectIn, nodeNameIn)
        { }

        public EventNode(Rect nodeRectIn, string nodeNameIn, EventObject eventInt) : base(nodeRectIn, nodeNameIn)
        {  DialogEvent = eventInt; }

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
            AddInputPort("Input", typeof(BaseNode), Port.Capacity.Multi);
            AddOutputPort("Next", typeof(BaseNode), Port.Capacity.Single);
        }

    }

    
}
