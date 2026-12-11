using EG.DialogEditor;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace EG.Dialog.Runtime
{
    public abstract class BaseNpc : MonoBehaviour
    {
        [SerializeField] protected DialogSave save;
        private RuntimeGraph runtimeGraph;

        private bool isInDialog = false;
        private bool isInChoice = false;

        private int currentNode => runtimeGraph.CurrentNode;
        private NodeBaseWrapper currentWrapper => runtimeGraph.CurrentWrapper;

        void Awake()
        { runtimeGraph = new RuntimeGraph(save); }

        public virtual void StartDialog()
        {
            isInDialog = true;
            ProcessNode();
        }

        public virtual void Advance()
        {
            if (isInDialog && isInChoice == false)
            {
                if (currentWrapper.Connections.Count > 0)
                {
                    if (runtimeGraph.NextNode(currentWrapper.Connections[0].OutputIndex))
                    { ProcessNode(); }
                    else
                    { EndDialog(); }
                }
                else
                { EndDialog(); }
            }
        }

        public virtual void Advance(int choice)
        {
            if (isInChoice)
            {
                foreach (var connection in currentWrapper.Connections)
                {
                    if (connection.OutputIndex == choice)
                    {
                        if (runtimeGraph.NextNode(connection.OutputIndex))
                        { ProcessNode(); }
                        else
                        { EndDialog(); }
                    }
                }
            }
        }

        protected virtual void ProcessNode()
        {
            switch (currentWrapper)
            {
                case StartNodeWrapper:
                    Advance();
                    break;
                case DialogNodeWrapper:
                    DisplayText(runtimeGraph.CurrentText, runtimeGraph.CurrentSpeaker);
                    break;

                case DecisionNodeWrapper:
                    DisplayChoices(runtimeGraph.CurrentChoice.ToArray());
                    isInChoice = true;
                    break;

                case EventNodeWrapper:
                    TriggerEvent(runtimeGraph.CurrentEvent);
                    Advance();
                    break;

                case CheckpointNodeWrapper:
                    runtimeGraph.TriggerCheckPoint();
                    Advance();
                    break;
            }
        }

        public virtual void EndDialog()
        {
            runtimeGraph.MoveToNode(runtimeGraph.CurrentCheckpoint);
            isInDialog = false;
        }

        public virtual void DisplayText(string text,string speaker)
        { Debug.Log($"Displaying text: {text}, Speaker: {speaker}"); }

        public virtual void DisplayChoices(string[] choices)
        { Debug.Log($"Displaying choices: {string.Join(", ", choices)}"); }

        public void TriggerEvent(UnityEvent eventIn)
        { eventIn?.Invoke(); }
    }
}
