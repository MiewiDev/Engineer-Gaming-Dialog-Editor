using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

public class PrototypeGraphView : GraphView
{
    public PrototypeGraphView()
    {
        SetupZoom(ContentZoomer.DefaultMinScale, ContentZoomer.DefaultMaxScale);

        this.AddManipulator(new ContentDragger());
        this.AddManipulator(new SelectionDragger());
        this.AddManipulator(new RectangleSelector());

        var grid = new GridBackground();
        Insert(0, grid);
        grid.StretchToParentSize();

        AddElement(CreateEntryNode());
    }

    // Nur Output -> Input, nicht auf sich selbst
    public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
    {
        return ports.ToList()
            .Where(p => p != startPort && p.node != startPort.node && p.direction != startPort.direction)
            .ToList();
    }

    // Rechtsklick-Menü
    public override void BuildContextualMenu(ContextualMenuPopulateEvent evt)
    {
        base.BuildContextualMenu(evt);
        var pos = contentViewContainer.WorldToLocal(evt.mousePosition);
        evt.menu.AppendAction("Add Dialogue Node", _ => CreateNode(new PrototypeDialogNode(pos,this)));
        evt.menu.AppendAction("Add Event Node", _ => CreateNode(new PrototypeEventNode(pos, this)));
        evt.menu.AppendAction("Add Descision Node", _ => CreateNode(new PrototypeDescisionNode(pos, this)));
        evt.menu.AppendAction("Add CheckPoint Node", _ => CreateNode(new PrototypeCheckPointNode(pos, this)));
    }

    public Vector2 GetViewCenter()
    {
        return contentViewContainer.WorldToLocal(layout.center);
    }

    public void ClearGraph()
    {
        DeleteElements(graphElements.ToList());
        AddElement(CreateEntryNode());
    }

    // ---------- Nodes ----------

    private PrototypeNode CreateEntryNode()
    {
        var node = new PrototypeStartNode(new Vector2(0, 0), this);

        node.RefreshExpandedState();
        node.RefreshPorts();
        return node;
    }

    public PrototypeNode CreateNode(PrototypeNode nodeType)
    {
        var node = nodeType;

        node.RefreshExpandedState();
        node.RefreshPorts();

        AddElement(node);
        return node;
    }
}
