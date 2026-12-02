using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using System;
using UnityEngine.UIElements;
using UnityEditor;

namespace EG.DialogEditor
{
    public class BaseNode : Node
    {
        public virtual string DefaultNodeName { get; protected set; } = "BaseNode";
        public string Guid { get; private set; }

        public string NodeName { get; protected set; }
        public Rect NodeRect { get; protected set; }
        protected Vector2 defaultNodeSize = new Vector2(150, 200);

        public List<Port> GetOutputPorts() 
        { 
            var outputPorts = new List<Port>();
            foreach (var item in outputContainer.Children())
            { if (item is Port port) outputPorts.Add(port); }
            return outputPorts;
        }

        public BaseNode(Rect nodeRectIn, string nodeNameIn)
        {
            Guid = System.Guid.NewGuid().ToString();
            NodeRect = new Rect(nodeRectIn.position, defaultNodeSize);
            SetPosition(NodeRect);

            // Set the node name, if null or empty, set to default node name
            NodeName = !string.IsNullOrEmpty(nodeNameIn) ? nodeNameIn : DefaultNodeName;
            title = NodeName;

            styleSheets.Add(AssetDatabase.LoadAssetAtPath<StyleSheet>("Assets/EG Dialog Editor/StyleSheets/NodeStyles.uss"));

            CreateFields();
            CreatePorts();
        }

        public virtual void CreateFields() { }

        public virtual void CreatePorts() { }

        #region Port Functions

        public void AddOutputPort(string portName, Type type, Port.Capacity cap = Port.Capacity.Single)
        {
            Port outputPort = GetPortInstance(Direction.Output, type, cap);
            outputPort.portName = portName;

            outputContainer.Add(outputPort);
        }

        public void AddInputPort(string portName, Type type, Port.Capacity cap = Port.Capacity.Multi)
        {
            Port inputPort = GetPortInstance(Direction.Input, type, cap);
            inputPort.portName = portName;
            inputContainer.Add(inputPort);
        }

        public Port GetPortInstance(Direction direction, Type type, Port.Capacity cap = Port.Capacity.Single)
        { return InstantiatePort(Orientation.Horizontal, direction, cap, type); }

        #endregion
    }
}
