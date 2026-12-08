using System;
using UnityEngine;

namespace EG.DialogEditor
{
    [Serializable]
    public class DialogNodeWrapper : NodeBaseWrapper
    {
        public string Text { get; private set; }
        public string Speaker { get; private set; }

        public DialogNodeWrapper(string guid, Rect nodePosition, string text,string speaker) : base(guid, nodePosition)
        { Text = text; Speaker = speaker; }
    }
}
