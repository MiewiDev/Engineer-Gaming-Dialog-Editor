using System;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "EventObject", menuName = "Scriptable Objects/EventObject")]
public class EventObject : ScriptableObject
{
    public UnityEvent Event;
}
