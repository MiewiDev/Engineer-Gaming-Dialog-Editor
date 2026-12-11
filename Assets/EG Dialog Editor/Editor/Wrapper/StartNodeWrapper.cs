using UnityEngine;
using System;

namespace EG.DialogEditor
{
    [Serializable]
    public class StartNodeWrapper : NodeBaseWrapper
    {
        public StartNodeWrapper(string guid, Rect nodePosition) : base(guid, nodePosition)
        {
        }
    }
}
