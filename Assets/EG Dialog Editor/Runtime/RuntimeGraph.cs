using EG.DialogEditor;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace EG.Dialog.Runtime
{
    public class RuntimeGraph
    {
        DialogSave save;
        public int CurrentNode { get; private set; } = 0;
        public NodeBaseWrapper CurrentWrapper { get { return save.nodes[CurrentNode]; } private set => CurrentWrapper = save.nodes[CurrentNode]; }

        public RuntimeGraph(DialogSave saveIn)
        { save = saveIn; }

        public string CurrentText
        {
            get
            {
                if (CurrentWrapper is DialogNodeWrapper dialogNode)
                { return dialogNode.Text; }
                else
                { return ""; }
            }
        }

        public string CurrentSpeaker
        {
            get
            {
                if (CurrentWrapper is DialogNodeWrapper dialogNode)
                { return dialogNode.Speaker; }
                else
                { return ""; }
            }
        }

        public UnityEvent CurrentEvent
        {
            get
            {
                if (CurrentWrapper is EventNodeWrapper eventNode)
                { return eventNode.Event.Event; }
                else
                { return null; }
            }
        }

        public int CurrentCheckpoint
        {
            get
            { return CurrentCheckpoint; }

            set 
            { 
              if (CurrentWrapper is CheckpointNodeWrapper checkpoint) 
              { CurrentCheckpoint = CurrentNode; } 
            }
        }

        public List<string> CurrentChoice
        {
            get
            {
                if (CurrentWrapper is DecisionNodeWrapper decisionNode)
                { return decisionNode.Options; }
                else
                { return null; }
            }
        }

        public void MoveToNode(int index)
        {
            if (index >= 0 && index < save.nodes.Count)
            { CurrentNode = index; }
            else
            { Debug.LogError($"Invalid node index: {index}"); }
        }

        public bool NextNode(int OutputPortIndex)
        {
            if (OutputPortIndex >= 0 && OutputPortIndex < CurrentWrapper.Connections.Count)
            {
                MoveToNode(CurrentWrapper.Connections[OutputPortIndex].TargetNodeIndex);
                return true;
            }
            else
            {
                Debug.LogError($"Invalid output port index: {OutputPortIndex}");
                return false;
            }
        }
    }
}
