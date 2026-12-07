using System;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "EventObject", menuName = "Engineer Gaming/EventObject")]
public class EventObject : ScriptableObject
{
    public UnityEvent Event;
}
