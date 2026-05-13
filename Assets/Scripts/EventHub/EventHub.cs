using System;
using System.Collections.Generic;
using UnityEngine;

public interface IEvent {}

public class EventHub
{
    private static EventHub _instance;
    public static EventHub Instance
    {
        get
        {
            if(_instance == null)
                _instance = new EventHub();
            return _instance;
        }
    }
    
    private readonly Dictionary<Type, Action<IEvent>> _eventDictionary = new Dictionary<Type, Action<IEvent>>();

    private readonly Dictionary<Delegate, Action<IEvent>> _delegateLookup = new Dictionary<Delegate, Action<IEvent>>();

    public void RegisterEvent<T>(Action<T> handler) where T : IEvent
    {
        if(_delegateLookup.ContainsKey(handler))    return;

        Action<IEvent> wrapper = (evt) => handler((T)evt);
        _delegateLookup[handler] = wrapper;

        Type type = typeof(T);
        if(_eventDictionary.ContainsKey(type))
        {
            _eventDictionary[type] += wrapper;
        }
        else
        {
            _eventDictionary[type] = wrapper;
        }
    }
   
    public void UnregisterEvent<T>(Action<T> handler) where T : IEvent
    {
        if(_delegateLookup.TryGetValue(handler, out Action<IEvent> wrapper))
        {
            Type type = typeof(T);
            if (_eventDictionary.ContainsKey(type))
            {
                _eventDictionary[type] -= wrapper;
                if (_eventDictionary[type] == null)
                {
                    _eventDictionary.Remove(type);
                }
            }
            _delegateLookup.Remove(handler);
        }
    }

    public void RaiseEvent<T>(T evt) where T : IEvent
    {
        Type type = typeof(T);
        if(_eventDictionary.TryGetValue(type, out Action<IEvent> handlers))
        {
            handlers?.Invoke(evt);
        }
    }

    public void Clear()
    {
        _eventDictionary.Clear();
        _delegateLookup.Clear();
    }


}