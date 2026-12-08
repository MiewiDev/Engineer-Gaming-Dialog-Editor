using UnityEngine;
using System.Collections.Generic;
using System;

namespace EG.DialogEditor
{
    [Serializable]
    public class DecisionNodeWrapper : NodeBaseWrapper
    {
        public List<string> Options = new List<string>();

        public DecisionNodeWrapper(string guid, Rect nodePosition, List<string> optionsIn) : base(guid, nodePosition)
        { Options = optionsIn; }
    }
}
