using System;
using UnityEngine;

namespace EG.DialogEditor
{
    [Serializable]
    public class EventNodeWrapper : NodeBaseWrapper
    {
        public EventObject Event { get; private set; }

        public EventNodeWrapper(string guid, Rect nodePosition,EventObject eventIn) : base(guid, nodePosition)
        { Event = eventIn; }
    }
}
