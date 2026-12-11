using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace EG.DialogEditor
{
    public class EventHandler : MonoBehaviour
    {
        [SerializeField] private List<EventWrapper> events = new List<EventWrapper>();

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Awake()
        {
            foreach (var eventW in events)
            {
                eventW.InsertEvent();
            }
        }
    }

    [Serializable]
    class EventWrapper
    {
        [SerializeField] private EventObject eventObect;
        [SerializeField] private UnityEvent eventToInsert;

        public void InsertEvent() 
        { eventObect.Event = eventToInsert; }
    }
}
