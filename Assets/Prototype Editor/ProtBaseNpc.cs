using System;
using UnityEngine;
using UnityEngine.Events;

public abstract class ProtBaseNpc : MonoBehaviour
{
    [SerializeField] private PrototypeDialogSave dialogSave;

    private PrototypeRuntimeGraph runtimeGraph;
    private bool isInDialog = false;
    private bool isInChoice = false;

    int currentNodeIndex => runtimeGraph.CurrentNodeIndex;

    public void Awake()
    {
        runtimeGraph = new PrototypeRuntimeGraph(dialogSave);
    }

    public virtual void StartDialog()
    {
        isInDialog = true;
        ProcessNode();
    }

    public virtual void Advance()
    {
        if (isInDialog && isInChoice == false)
        {
            if (dialogSave.nodes.Count > currentNodeIndex + 1)
            {
                if (runtimeGraph.NextNode(runtimeGraph.GetCurrentNode().Connections[0].OutputIndex))
                { ProcessNode(); }
                else
                { EndDialog(); }
            }
            else { EndDialog(); }
        }
    }


    public virtual void Advance(int choice)
    {
        if (isInChoice)
        {
            foreach (var connection in runtimeGraph.GetCurrentNode().Connections)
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
        var node = runtimeGraph.GetCurrentNode();
        switch (node)
        {
            case ProtStartNodeWrapper:
                Advance();
                break;
            case ProtDialogNodeWrapper:
                DisplayText(runtimeGraph.CurrentText);
                break;

            case ProtDecisionNodeWrapper:
                DisplayChoices(runtimeGraph.CurrentChoice.ToArray());
                isInChoice = true;
                break;

            case ProtEventNodeWrapper:
                TriggerEvent(runtimeGraph.CurrentEvent);
                Advance();
                break;

            case ProtCheckpointNodeWrapper:
                Advance();
                break;
        }
    }

    public virtual void EndDialog() 
    { isInDialog = false; }

    public virtual void DisplayText(string text)
    { Debug.Log($"Displaying text: {text}"); }

    public virtual void DisplayChoices(string[] choices)
    { Debug.Log($"Displaying choices: {string.Join(", ", choices)}"); }

    public void TriggerEvent(UnityEvent eventIn)
    { eventIn?.Invoke(); }

}
