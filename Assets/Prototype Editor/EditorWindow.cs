using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

public class PrototypeEditorWindow : EditorWindow
{
    public static PrototypeEditorWindow Instance { get; private set; }
    private PrototypeGraphView _graphView;

    [MenuItem("Tools/Dialogue Editor")]
    public static PrototypeEditorWindow Open()
    {
        var window = GetWindow<PrototypeEditorWindow>();
        window.titleContent = new GUIContent("Dialogue Editor");
        window.minSize = new Vector2(500, 300);
        Instance = window;
        return window;
    }

    private void OnEnable()
    {
        BuildGraphView();
        BuildToolbar();
    }

    private void OnDisable()
    {
        if (_graphView != null)
            rootVisualElement.Remove(_graphView);
    }

    public void Load(PrototypeDialogSave save)
    {
        _graphView.DeleteElements(_graphView.graphElements.ToList());

        var nodesCreated = new List<PrototypeNode>();

        foreach (var wrapper in save.nodes)
        {
            switch (wrapper)
            {
                case ProtStartNodeWrapper startNode:
                    nodesCreated.Add(_graphView.CreateNode(new PrototypeStartNode(startNode.NodePosition.position, _graphView) { Guid = startNode.Guid }));
                    break;
                case ProtDialogNodeWrapper dialogNode:
                    nodesCreated.Add(_graphView.CreateNode(new PrototypeDialogNode(dialogNode.NodePosition.position, _graphView) { Guid = dialogNode.Guid }));
                    break;
                case ProtEventNodeWrapper eventNode:
                    nodesCreated.Add(_graphView.CreateNode(new PrototypeEventNode(eventNode.NodePosition.position, _graphView) { Guid = eventNode.Guid }));
                    break;
                case ProtDecisionNodeWrapper decisionNode:

                    nodesCreated.Add(_graphView.CreateNode(new PrototypeDescisionNode(decisionNode.NodePosition.position, _graphView) 
                    { Guid = decisionNode.Guid, }));

                    var node = nodesCreated.Last() as PrototypeDescisionNode;
                    node.outputContainer.Clear();
                    foreach (var choice in decisionNode.Options)
                    { node.AddChoicePort(choice); }

                    break;
                case ProtCheckpointNodeWrapper checkpointNode:
                    nodesCreated.Add(_graphView.CreateNode(new PrototypeCheckPointNode(checkpointNode.NodePosition.position, _graphView) { Guid = checkpointNode.Guid }));
                    break;
            }
        }

        for (int i = 0; i < nodesCreated.Count; i++)
        {
            var wrapper = save.nodes[i];
            var node = nodesCreated[i];
            foreach (var connection in wrapper.Connections)
            {
                Port outputPort = null;
                if ( node.GetType() != typeof(PrototypeDescisionNode)) 
                { outputPort = node.GetOutputPorts[connection.OutputIndex]; }
                else 
                { outputPort = node.GetOutputPorts[connection.OutputIndex + 1]; }


                var targetNode = nodesCreated[connection.TargetNodeIndex];
                var inputPort = targetNode.inputContainer[0] as Port;
                if (outputPort != null && inputPort != null)
                {
                    var edge = outputPort.ConnectTo(inputPort);
                    _graphView.AddElement(edge);
                }

                Debug.Log($"Connecting {node.title} to {targetNode.title} via output port {connection.OutputIndex}");
            }
        }
    }

    private void Save(string saveName)
    {
        #region Node Stuff 
        
        var nodes = _graphView.nodes.ToList().OfType<PrototypeNode>().ToList();
        List<ProtNodeBaseWrapper> wrappers = new List<ProtNodeBaseWrapper>();

        foreach (var node in nodes)
        {
            switch (node)
            {
                case PrototypeStartNode startNode:
                    wrappers.Add(new ProtStartNodeWrapper(node.GetPosition(), startNode.Guid));
                    break;
                case PrototypeDialogNode dialogNode:
                    wrappers.Add(new ProtDialogNodeWrapper(node.GetPosition(), dialogNode.Guid));
                    break;
                case PrototypeEventNode eventNode:
                    wrappers.Add(new ProtEventNodeWrapper(node.GetPosition(), eventNode.Guid));
                    break;
                case PrototypeDescisionNode decisionNode:
                    wrappers.Add(new ProtDecisionNodeWrapper(node.GetPosition(), decisionNode.Guid, decisionNode.Choices()));
                    break;
                case PrototypeCheckPointNode checkpointNode:
                    wrappers.Add(new ProtCheckpointNodeWrapper(node.GetPosition(), checkpointNode.Guid));
                    break;
            }
        }

        for (int i = 0; i < wrappers.Count; i++)
        {
            var ports = nodes[i].GetOutputPorts;
            Debug.Log($"Node {nodes[i].title} has {ports.Count} output ports.");

            for (int j = 0; j < ports.Count; j++)
            {
                foreach (var edge in ports[j].connections)
                {
                    var targetNode = edge.input.node as PrototypeNode;
                    int targetIndex = nodes.IndexOf(targetNode);
                    wrappers[i].Connections.Add(new ProtConnection() { OutputIndex = j, TargetNodeIndex = targetIndex });

                    Debug.Log($"Saving connection from {nodes[i].title} to {targetNode.title} via output port {j}");
                }
            }
        }

        #endregion

        // the final save
        PrototypeDialogSave asset = ScriptableObject.CreateInstance<PrototypeDialogSave>();
        asset.Init(wrappers);

        if (saveName == "" || saveName == null) 
        { saveName = "Save"; }

        AssetDatabase.CreateAsset(asset, $"Assets/{saveName}.asset");
        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.FocusProjectWindow();
        Selection.activeObject = asset;
    }


    private void BuildGraphView()
    {
        _graphView = new PrototypeGraphView { name = "Dialogue Graph" };
        _graphView.style.flexGrow = 1;
        rootVisualElement.Add(_graphView);
    }

    private void BuildToolbar()
    {
        var toolbar = new Toolbar();

        #region AddNodes
        var addNodeButton = new Button(() => _graphView.CreateNode(new PrototypeDialogNode(_graphView.GetViewCenter(), _graphView)))
        { text = "+ Dialog Node" };
        toolbar.Add(addNodeButton);

        var addEventNodeButton = new Button(() => _graphView.CreateNode(new PrototypeEventNode(_graphView.GetViewCenter(), _graphView)))
        { text = "+ Event Node" };
        toolbar.Add(addEventNodeButton);

        #endregion

        var clearButton = new Button(() => _graphView.ClearGraph()) { text = "Clear" };
        toolbar.Add(clearButton);

        #region Save

        string saveName = "";
        var saveNameField = new TextField("SaveName: ") { value = saveName };
        saveNameField.Q<Label>().style.minWidth = 50;
        saveNameField.style.minWidth = 180;

        saveNameField.RegisterValueChangedCallback(value =>
        { saveName = value.newValue; });

        saveNameField.SetValueWithoutNotify(saveName);
        toolbar.Add(saveNameField);


        var save = new Button(() => Save(saveName)) { text = "Save" };
        toolbar.Add(save);

        #endregion

        #region Load

        var loadField = new ObjectField("Load: ") { objectType = typeof(PrototypeDialogSave) };
        loadField.Q<Label>().style.minWidth = 50;
        loadField.style.minWidth = 180;

        loadField.RegisterValueChangedCallback(value =>
        {
            if (value.newValue is PrototypeDialogSave saveAsset)
            {
                Load(saveAsset);
            }
        });
        toolbar.Add(loadField);

        #endregion

        rootVisualElement.Insert(0, toolbar);
    }
}
