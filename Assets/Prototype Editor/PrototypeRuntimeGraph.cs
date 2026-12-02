using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PrototypeRuntimeGraph
{
    PrototypeDialogSave save;
    public int CurrentNodeIndex = 0;
    public int CurrentCheckpointIndex = 0;

    public string CurrentText
    {
        get
        {
            var currentNode = GetCurrentNode();
            if (currentNode is ProtDialogNodeWrapper dialogNode)
            { return "there is Text"; }
            else
            { return ""; }
        }
    }

    public UnityEvent CurrentEvent
    {
        get
        {
            UnityEvent eventToReturn = new UnityEvent();
            eventToReturn.AddListener(() => EventTriggered());

            var currentNode = GetCurrentNode();
            if (currentNode is ProtEventNodeWrapper eventNode)
            { return eventToReturn; }
            else
            { return null; }
        }
    }

    void EventTriggered()
    { Debug.Log("Event Triggered"); }
    
    public int CurrentCheckpoint
    {
        get
        {
            var currentNode = GetCurrentNode();
            if (currentNode is ProtCheckpointNodeWrapper checkpointNode)
            { return  CurrentCheckpointIndex = CurrentNodeIndex; }
            else
            { return -1; }
        }
    }

    public List<string> CurrentChoice
    {
        get
        {
            var currentNode = GetCurrentNode();
            if (currentNode is ProtDecisionNodeWrapper decisionNode)
            { return decisionNode.Options; }
            else
            { return null; }
        }
    }

    public PrototypeRuntimeGraph(PrototypeDialogSave saveIn)
    { save = saveIn; }

    public ProtNodeBaseWrapper GetCurrentNode()
    { return save.nodes[CurrentNodeIndex]; }

    public void MoveToNode(int index)
    {
        if (index >= 0 && index < save.nodes.Count)
        { CurrentNodeIndex = index; }
        else
        { Debug.LogError($"Invalid node index: {index}"); }
    }

    public bool NextNode(int OutputPortIndex)
    {
        var currentNode = GetCurrentNode();
        if (OutputPortIndex >= 0 && OutputPortIndex < currentNode.Connections.Count)
        { 
            MoveToNode(currentNode.Connections[OutputPortIndex].TargetNodeIndex);
            return true;
        }
        else
        { 
            Debug.LogError($"Invalid output port index: {OutputPortIndex}"); 
            return false;
        }
    }

}
