using KurrentDB.Client;

namespace NiallMaloney.EventSourcing.Aggregates;

public class AggregateRepository(EventStoreClient eventStore)
{
    private readonly EventStoreClient _eventStore = eventStore;

    public async Task<T> LoadAggregate<T>(string id) where T : Aggregate, new()
    {
        var streamName = AggregateUtilities.GetStreamName<T>(id);
        var events = await _eventStore.ReadStreamFromBeginningAsync(streamName, true);

        T aggregate = new() { Id = id };
        if (events is null)
        {
            return aggregate;
        }

        await foreach (var evnt in events)
        {
            aggregate.ReplayEvent(evnt);
        }

        return aggregate;
    }

    public async Task SaveAggregate<T>(T aggregate) where T : Aggregate
    {
        var streamName = AggregateUtilities.GetStreamName<T>(aggregate.Id);

        var unsavedEvents = aggregate.UnsavedEvents;
        if (!unsavedEvents.Any())
        {
            return;
        }

        var expectedState = aggregate.SavedRevision ?? StreamState.NoStream;
        var streamState = await _eventStore.AppendToStreamAsync(streamName, expectedState, unsavedEvents);

        aggregate.CommitSavedEvents(unsavedEvents.Length, (ulong)streamState.ToInt64());
    }
}
