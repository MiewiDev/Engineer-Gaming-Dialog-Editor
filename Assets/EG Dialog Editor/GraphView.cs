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
        public DialogEditorGraphView()
        {
            SetupZoom(ContentZoomer.DefaultMinScale, ContentZoomer.DefaultMaxScale);

            this.AddManipulator(new ContentDragger());
            this.AddManipulator(new SelectionDragger());
            this.AddManipulator(new RectangleSelector());

            GridBackground grid = new GridBackground();
            grid.name = "GridBackground";
            grid.styleSheets.Add(AssetDatabase.LoadAssetAtPath<StyleSheet>("Assets/EG Dialog Editor/StyleSheets/GraphViewStyles.uss"));
            grid.StretchToParentSize();
            Insert(0, grid);

            CreateEntryNode();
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
            evt.menu.AppendAction("Add Node/Add Dialogue Node", _ => CreateNode(new DialogNode(pos, null)));
            evt.menu.AppendAction("Add Node/Add Event Node", _ => CreateNode(new EventNode(pos, null)));
            evt.menu.AppendAction("Add Node/Add Decision Node", _ => CreateNode(new DecisionNode(pos, null)));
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

        BaseNode CreateEntryNode()
        {
            var entryNode = new BaseNode(new Rect(100, 100, 150, 200), "Entry Node");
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
            return node;
        }

        #endregion
    }
}
