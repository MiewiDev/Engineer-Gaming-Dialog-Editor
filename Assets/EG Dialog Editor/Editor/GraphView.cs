using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace EG.DialogEditor
{
    public class DialogEditorGraphView : GraphView
    {
        private List<BaseNode> clipboard = new List<BaseNode>();
        public DialogEditorGraphView()
        {
            SetupZoom(ContentZoomer.DefaultMinScale, ContentZoomer.DefaultMaxScale);

            this.AddManipulator(new ContentDragger());
            this.AddManipulator(new SelectionDragger());
            this.AddManipulator(new RectangleSelector());

            serializeGraphElements += CopyOperation;
            canPasteSerializedData += CanPaste;
            unserializeAndPaste += UnserializeAndPaste;

            GridBackground grid = new GridBackground();
            grid.name = "GridBackground";
            grid.styleSheets.Add(AssetDatabase.LoadAssetAtPath<StyleSheet>("Assets/EG Dialog Editor/Editor/StyleSheets/GraphViewStyles.uss"));
            grid.StretchToParentSize();
            Insert(0, grid);

            CreateEntryNode();
        }

        private string CopyOperation(IEnumerable<GraphElement> elements)
        {
            clipboard.Clear();
            foreach (var element in elements)
            {
                if (element is BaseNode node)
                { clipboard.Add(node); }
            }
            if (clipboard.Count == 0)
            { return string.Empty; }
            return "nodes";
        }

        private bool CanPaste(string data)
        {
            return clipboard.Count > 0;
        }

        private void UnserializeAndPaste(string operationName, string data)
        {
            if (clipboard.Count > 0)
            {
                var newNodes = new List<BaseNode>();
                foreach (var node in clipboard)
                {
                    BaseNode newNode = null;
                    switch (node)
                    {
                        case DialogNode dialogNode:
                            newNode = CreateNode(new DialogNode(
                                node.GetPosition(),
                                dialogNode.Text,
                                dialogNode.TalkerName
                            ));
                            break;
                        case EventNode eventNode:
                            newNode = CreateNode(new EventNode(node.GetPosition(), eventNode.DialogEvent));
                            break;
                        case DecisionNode decisionNode:
                            newNode = CreateNode(new DecisionNode(node.GetPosition(), decisionNode.Options));
                            break;
                        case CheckpointNode checkpointNode:
                            newNode = CreateNode(new CheckpointNode(node.GetPosition()));
                            break;
                    }

                    AddElement(newNode);
                    newNode.SetPosition(new Rect(node.GetPosition().position + new Vector2(20, 20), node.GetPosition().size));
                    ClearSelection();
                    AddToSelection(newNode);
                }
            }
        }

        public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
        {
            return ports.ToList()
                .Where(p => p != startPort && p.node != startPort.node && p.direction != startPort.direction)
                .ToList();
        }

        public override void BuildContextualMenu(ContextualMenuPopulateEvent evt)
        {
            base.BuildContextualMenu(evt);
            Rect pos = new Rect(contentViewContainer.WorldToLocal(evt.mousePosition), Vector2.zero);
            evt.menu.AppendAction("Add Node/Add Dialogue Node", _ => CreateNode(new DialogNode(pos,null,null)));
            evt.menu.AppendAction("Add Node/Add Event Node", _ => CreateNode(new EventNode(pos, null)));
            evt.menu.AppendAction("Add Node/Add Decision Node", _ => CreateNode(new DecisionNode(pos,null)));
            evt.menu.AppendAction("Add Node/Add Checkpoint Node", _ => CreateNode(new CheckpointNode(pos)));
        }

        #region GraphView Useful Functions

        public void ClearGraph()
        {
            DeleteElements(graphElements.ToList());
            CreateEntryNode();
        }

        public Vector2 GetViewCenter()
        { return contentViewContainer.WorldToLocal(layout.center); }

        #endregion

        #region Nodes

        public BaseNode CreateEntryNode()
        {
            var entryNode = new BaseNode(new Rect(100, 100, 150, 200));
            entryNode.AddOutputPort("Next", typeof(BaseNode), Port.Capacity.Single);

            entryNode.RefreshExpandedState();
            entryNode.RefreshPorts();

            AddElement(entryNode);
            return entryNode;
        }

        public BaseNode CreateNode(BaseNode nodeType)
        {
            var node = nodeType;

            node.RefreshExpandedState();
            node.RefreshPorts();

            AddElement(node);

            node.selected = true;
            FrameSelection();
            return node;
        }

        #endregion
    }
}
