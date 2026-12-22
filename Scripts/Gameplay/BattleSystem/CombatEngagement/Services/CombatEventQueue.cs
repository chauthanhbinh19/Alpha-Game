using System;
using System.Collections.Generic;
using UnityEngine;

public class CombatEventQueue
{
    private readonly int _maxDeferredEvents;
    private readonly Func<bool> _isBlocked;
    private readonly Queue<Action> _deferredEvents = new Queue<Action>();
    private bool _isProcessing;

    public CombatEventQueue(Func<bool> isBlocked, int maxDeferredEvents = 128)
    {
        _isBlocked = isBlocked ?? (() => false);
        _maxDeferredEvents = Math.Max(1, maxDeferredEvents);
    }

    public void EnqueueOrRun(Action combatEvent)
    {
        if (combatEvent == null) return;

        if (_isBlocked() || _isProcessing)
        {
            _deferredEvents.Enqueue(combatEvent);
            return;
        }

        _isProcessing = true;
        try
        {
            combatEvent();
            DrainQueue();
        }
        finally
        {
            _isProcessing = false;
        }
    }

    public void DrainDeferred()
    {
        if (_isBlocked() || _isProcessing || _deferredEvents.Count == 0) return;

        _isProcessing = true;
        try
        {
            DrainQueue();
        }
        finally
        {
            _isProcessing = false;
        }
    }

    private void DrainQueue()
    {
        int processed = 0;
        while (_deferredEvents.Count > 0 && processed < _maxDeferredEvents)
        {
            Action combatEvent = _deferredEvents.Dequeue();
            combatEvent();
            processed++;
        }

        if (_deferredEvents.Count > 0)
        {
            _deferredEvents.Clear();
            Debug.LogWarning($"[CombatEngagementEngine] Stopped a passive event chain after {_maxDeferredEvents} deferred events.");
        }
    }
}
