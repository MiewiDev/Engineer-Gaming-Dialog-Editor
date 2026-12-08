using System;
using UnityEngine;

namespace EG.DialogEditor
{
    [Serializable]
    public class CheckpointNodeWrapper : NodeBaseWrapper
    {
        public CheckpointNodeWrapper(string guid, Rect nodePosition) : base(guid, nodePosition)
        { }
    }
}
