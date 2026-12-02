using System;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

public class PrototypeNode : Node
{
    protected string guid;
    protected virtual string nodeTitle() => "";
    protected PrototypeGraphView graphView;
    protected Vector2 defaultNodeSize = new Vector2(150, 200);

    public string Guid
    { get { return guid; } set { guid = value; } }

    protected List<Port> outputPorts = new List<Port>() ;
    public List<Port> GetOutputPorts => outputPorts;

    public PrototypeNode(Vector2 positionIn, PrototypeGraphView graphViewIn)
    {
        SetPosition(new Rect(positionIn, defaultNodeSize));
        guid = System.Guid.NewGuid().ToString();
        title = nodeTitle();

        CreateFields();
        CreatePorts();
    }

    public virtual void CreateFields()
    {
    }

    public virtual void CreatePorts()
    {

    }

    public void AddOutputPort(string portName, Type type, Port.Capacity cap = Port.Capacity.Single)
    {
        Port outputPort = GetPortInstance(Direction.Output, type, cap);
        outputPort.portName = portName;

        outputPorts.Add(outputPort);
        outputContainer.Add(outputPort);
    }

    public void AddInputPort(string portName,Type type ,Port.Capacity cap = Port.Capacity.Multi)
    {
        Port inputPort = GetPortInstance(Direction.Input, type, cap);
        inputPort.portName = portName;
        inputContainer.Add(inputPort);
    }

    public Port GetPortInstance(Direction direction, Type type, Port.Capacity cap = Port.Capacity.Single)
    {
        return InstantiatePort(Orientation.Horizontal, direction, cap, type);
    }
}
