using System;
using System.Collections.Generic;
using UnityEngine;

namespace EG.DialogEditor
{
    [Serializable]
    public class Connection
    {
        public int OutputIndex;
        public int TargetNodeIndex = -1;
    }
    [Serializable]
    public class NodeBaseWrapper
    {
        public string Guid { get; private set; }

        public List<Connection> Connections = new List<Connection>();
        public Rect NodePosition { get; private set; }

        public NodeBaseWrapper(string guid, Rect nodePosition)
        { Guid = guid; NodePosition = nodePosition; }
    }
}
