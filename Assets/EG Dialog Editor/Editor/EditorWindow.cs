using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace EG.DialogEditor
{
    public class DialogEditorWindow : EditorWindow
    {
        public static DialogEditorWindow Instance { get; private set; }
        private DialogEditorGraphView graphView;
        private DialogSave currentSave;


        [MenuItem("EngineerGaming/Dialogue Editor")]
        public static DialogEditorWindow Open()
        {
            var window = GetWindow<DialogEditorWindow>();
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
            if (graphView != null)
            { rootVisualElement.Remove(graphView); }
        }

        private void BuildGraphView()
        {
            graphView = new DialogEditorGraphView { name = "Dialogue Graph" };
            graphView.style.flexGrow = 1;

            rootVisualElement.Add(graphView);
        }

        private void BuildToolbar()
        {
            var toolbar = new Toolbar();

            StyleSheet toolbarStyleSheet = AssetDatabase.LoadAssetAtPath<StyleSheet>("Assets/EG Dialog Editor/Editor/StyleSheets/ToolbarStyles.uss");
            toolbar.styleSheets.Add(toolbarStyleSheet);

            var label = new Label("EG Dialogue Editor");
            label.name = "ToolbarLabel";
            toolbar.Add(label);

            Rect viewCenterRect = new Rect(graphView.GetViewCenter(), Vector2.zero);

            #region AddNodes

            // Create Node Dropdown
            List<string> nodeTypes = new List<string>() { "+ DialogNode", "+ Event Node", "+ Decision Node", "+ Checkpoint Node" };
            var nodeDropdown = new DropdownField() 
            { name = "NodeDropdown" };
            nodeDropdown.AddToClassList("NodeCreate");

            nodeDropdown.choices = nodeTypes;
            string choice = nodeTypes[0];

            nodeDropdown.RegisterValueChangedCallback(evt =>
            { choice = evt.newValue; });
            toolbar.Add(nodeDropdown);


            // Create Node Button
            var CreateNode = new Button()
            { text = "+ Create Node" };

            CreateNode.AddToClassList("NodeCreate");

            CreateNode.clicked += () =>
            {
                switch (choice)
                {
                    case "+ DialogNode":
                        graphView.CreateNode(new DialogNode(viewCenterRect));
                        break;
                    case "+ Event Node":
                        graphView.CreateNode(new EventNode(viewCenterRect));
                        break;
                    case "+ Decision Node":
                        graphView.CreateNode(new DecisionNode(viewCenterRect));
                        break;
                    case "+ Checkpoint Node":
                        graphView.CreateNode(new CheckpointNode(viewCenterRect));
                        break;
                }
            };

            toolbar.Add(CreateNode);

            #endregion

            VisualElement SaveClearContainer = new VisualElement();
            SaveClearContainer.AddToClassList("SaveLoad");

            #region Load

            var loadField = new ObjectField("Load: ") { objectType = typeof(DialogSave) };
            loadField.Q<Label>().style.minWidth = 40;
            loadField.style.minWidth = 180;

            var LoadButton = new Button(() => Load(currentSave)) 
            { text = "Load", name = "LoadButton", visible = false };

            loadField.RegisterValueChangedCallback(value =>
            {
                SaveClearContainer.Add(LoadButton);

                if (value.newValue is DialogSave saveAsset)
                {
                    currentSave = saveAsset;
                    LoadButton.visible = true;
                }
                if(value.newValue == null) 
                { LoadButton.visible = false; }
            });
            SaveClearContainer.Add(loadField);

            #endregion

            #region Save

            // Create SaveName Field
            string saveName = "";
            var saveNameField = new TextField("SaveName: ") { value = saveName };
            saveNameField.Q<Label>().style.minWidth = 50;
            saveNameField.style.minWidth = 280;

            saveNameField.RegisterValueChangedCallback(value =>
            { saveName = value.newValue; });

            saveNameField.SetValueWithoutNotify(saveName);
            SaveClearContainer.Add(saveNameField);

            // Create Save Button
            var save = new Button(() => { loadField.value = Save(saveName); }) 
            { text = "Save", name = "SaveButton" };

            SaveClearContainer.Add(save);

            #endregion

            // create Clear Button
            var clearButton = new Button(() => graphView.ClearGraph())
            { text = "Clear" , name = "ClearButton" };

            SaveClearContainer.Add(clearButton);
            toolbar.Add(SaveClearContainer);

            rootVisualElement.Insert(0, toolbar);
        }

        #region Save/Load

        internal DialogSave Save(string saveName)
        {

            #region Node Stuff 

            var nodes = graphView.nodes.ToList().OfType<BaseNode>().ToList();
            List<NodeBaseWrapper> wrappers = new List<NodeBaseWrapper>();

            foreach (var node in nodes)
            {
                switch (node)
                {
                    case DialogNode dialogNode:
                        wrappers.Add(new DialogNodeWrapper(node.Guid, node.GetPosition(), dialogNode.Text, dialogNode.TalkerName));
                        break;
                    case EventNode eventNode:
                        wrappers.Add(new EventNodeWrapper(eventNode.Guid, node.GetPosition(), eventNode.DialogEvent));
                        break;
                    case DecisionNode decisionNode:
                        wrappers.Add(new DecisionNodeWrapper(decisionNode.Guid, node.GetPosition(), decisionNode.Options));
                        break;
                    case CheckpointNode checkpointNode:
                        wrappers.Add(new CheckpointNodeWrapper(checkpointNode.Guid, node.GetPosition() ));
                        break;
                    default :
                        wrappers.Add(new StartNodeWrapper(node.Guid, node.GetPosition()));
                        break;
                }
            }

            for (int i = 0; i < wrappers.Count; i++)
            {
                var ports = nodes[i].GetOutputPorts();
                Debug.Log($"Node {nodes[i].title} has {ports.Count} output ports.");

                for (int j = 0; j < ports.Count; j++)
                {
                    foreach (var edge in ports[j].connections)
                    {
                        var targetNode = edge.input.node as BaseNode;
                        int targetIndex = nodes.IndexOf(targetNode);
                        wrappers[i].Connections.Add(new Connection() { OutputIndex = j, TargetNodeIndex = targetIndex });

                        Debug.Log($"Saving connection from {nodes[i].title} to {targetNode.title} via output port {j}");
                    }
                }
            }

            #endregion

            // the final save
            DialogSave asset = ScriptableObject.CreateInstance<DialogSave>();
            asset.Init(wrappers);

            if (saveName == "" || saveName == null)
            { saveName = "Save"; }

            AssetDatabase.CreateAsset(asset, $"Assets/{saveName}.asset");
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.FocusProjectWindow();
            Selection.activeObject = asset;

            return asset;
        }

        internal void Load(DialogSave saveAsset)
        {
            graphView.DeleteElements(graphView.graphElements.ToList());

            var nodesCreated = new List<BaseNode>();

            // Create nodes foreach wrapper in the save asset
            foreach (var wrapper in saveAsset.nodes)
            {
                switch (wrapper)
                {
                    case StartNodeWrapper startNode:
                        var node = graphView.CreateEntryNode();
                        nodesCreated.Add(node);
                        node.SetGuid(startNode.Guid);
                        break;

                    case DialogNodeWrapper dialogNode:
                        node = graphView.CreateNode(new DialogNode(dialogNode.NodePosition));
                        nodesCreated.Add(node);
                        node.SetGuid(dialogNode.Guid);
                        break;

                    case EventNodeWrapper eventNode:
                        node = graphView.CreateNode(new EventNode(eventNode.NodePosition));
                        nodesCreated.Add(node);
                        node.SetGuid(eventNode.Guid);
                        break;

                    case DecisionNodeWrapper decisionNode:
                        node = graphView.CreateNode(new DecisionNode(decisionNode.NodePosition));
                        nodesCreated.Add(node);
                        node.SetGuid(decisionNode.Guid);

                        node.outputContainer.Clear();
                        DecisionNode descitsionNode = node as DecisionNode;
                        foreach (var choice in decisionNode.Options)
                        { descitsionNode.AddChoicePort(choice); }
                        break;

                    case CheckpointNodeWrapper checkpointNode:
                        node = graphView.CreateNode(new CheckpointNode(checkpointNode.NodePosition));
                        nodesCreated.Add(node);
                        node.SetGuid(checkpointNode.Guid);
                        break;

                }
            }

            // Connect the nodes
            for (int i = 0; i < nodesCreated.Count; i++)
            {
                var wrapper = saveAsset.nodes[i];
                var node = nodesCreated[i];
                foreach (var connection in wrapper.Connections)
                {
                    Port outputPort = null;
                    if (node.GetType() != typeof(DecisionNode))
                    { outputPort = node.GetOutputPorts()[connection.OutputIndex]; }
                    else
                    { outputPort = node.GetOutputPorts()[connection.OutputIndex + 1]; }


                    var targetNode = nodesCreated[connection.TargetNodeIndex];
                    var inputPort = targetNode.inputContainer[0] as Port;
                    if (outputPort != null && inputPort != null)
                    {
                        var edge = outputPort.ConnectTo(inputPort);
                        graphView.AddElement(edge);
                    }

                    Debug.Log($"Connecting {node.title} to {targetNode.title} via output port {connection.OutputIndex}");
                }
            }
        }

        #endregion
    }
}
