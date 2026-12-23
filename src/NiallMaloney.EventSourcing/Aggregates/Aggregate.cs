using System.Collections.Immutable;
using KurrentDB.Client;

namespace NiallMaloney.EventSourcing.Aggregates;

public abstract class Aggregate
{
    private readonly string? _id;

    public string Id
    {
        get => _id ?? throw new InvalidOperationException("No ID set.");
        init => _id = value;
    }

    public int Version { get; protected set; }

    private ImmutableArray<EventEnvelope<IEvent>> _savedEvents = [];
    internal ImmutableArray<EventEnvelope<IEvent>> SavedEvents => _savedEvents;
    internal StreamState SavedRevision { get; private set; } = StreamState.NoStream;

    private readonly Queue<IEvent> _unsavedEvents = new();
    public ImmutableArray<IEvent> UnsavedEvents => [.. _unsavedEvents];

    private readonly Dictionary<Type, Action<IEvent>> _handlers = [];

    internal void CommitSavedEvents(int count, StreamState savedRevision)
    {
        if (count < 0 || count > _unsavedEvents.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(count));
        }

        for (var i = 0; i < count; i++)
        {
            _unsavedEvents.Dequeue();
        }

        SavedRevision = savedRevision;
    }

    protected void When<T>(Action<T> handler) where T : class, IEvent
    {
        _handlers.Add(typeof(T),
            e => handler(e as T ??
                         throw new InvalidOperationException(
                             $"Cannot apply event, as event cannot be cast to \"{typeof(T).Name}\".")));
    }

    protected void RaiseEvent(IEvent evnt)
    {
        ApplyEvent(evnt);
        _unsavedEvents.Enqueue(evnt);
    }

    internal void ReplayEvent(EventEnvelope<IEvent> eventEnvelope)
    {
        ApplyEvent(eventEnvelope.Event);
        SavedRevision = eventEnvelope.Metadata.AggregatedStreamPosition;
        _savedEvents = _savedEvents.Add(eventEnvelope);
    }

    private void ApplyEvent(IEvent evnt)
    {
        var eventType = evnt.GetType();
        if (!_handlers.TryGetValue(eventType, out var handler))
        {
            throw new InvalidOperationException($"No handler for {eventType}.");
        }

        handler.Invoke(evnt);
        Version++;
    }
}
