using System.Reflection;
using KurrentDB.Client;
using NiallMaloney.EventSourcing.IntegrationTests.Events;

namespace NiallMaloney.EventSourcing.IntegrationTests;

// run eventstore-init.sh before running these tests as they rely on an ES instance
[Trait("Category", "Integration")]
public class EventStoreTests
{
    private readonly EventStoreClient _client;

    public EventStoreTests()
    {
        var kurrentDBClient =
            new KurrentDBClient(KurrentDBClientSettings.Create(Options.KurrentDB.ConnectionString));
        var serializer = new EventSerializer(Assembly.GetAssembly(typeof(UnitTested))!);
        _client = new EventStoreClient(kurrentDBClient, serializer);
    }

    [Fact]
    public async Task CanWriteAndReadAnEvent()
    {
        //Arrange
        var streamId = Guid.NewGuid().ToString();
        var testId = Guid.NewGuid().ToString();
        var unitTested = new UnitTested(testId);
        var ct = TestContext.Current.CancellationToken;

        //Act
        await _client.AppendToStreamAsync(streamId, StreamState.NoStream, [unitTested], cancellationToken: ct);

        var enumerable =
            await _client.ReadStreamAsync(streamId, StreamPosition.Start, Direction.Forwards,
                resolveLinkTos: true, cancellationToken: ct);

        //Assert
        var events = await enumerable!.ToListAsync(cancellationToken: ct);
        events.Count.ShouldBe(1);

        var envelope = events.Single();

        var evnt = envelope.Event as UnitTested;
        evnt.ShouldBeOfType<UnitTested>();
        evnt.TestId.ShouldBe(testId);

        var metadata = envelope.Metadata;
        metadata.EventId.ShouldBeOfType<Uuid>();
        metadata.StreamPosition.ShouldBe(0UL);
        metadata.AggregatedStreamPosition.ShouldBe(0UL);
    }

    [Fact]
    public async Task CanReadAStreamFromBeginning()
    {
        //Arrange
        var streamId = Guid.NewGuid().ToString();
        var testId = Guid.NewGuid().ToString();
        UnitTested[] unitTestedEvents = [new(testId), new(testId), new(testId)];
        var ct = TestContext.Current.CancellationToken;

        //Act
        await _client.AppendToStreamAsync(streamId, StreamState.NoStream, unitTestedEvents, cancellationToken: ct);

        var enumerable = await _client.ReadStreamFromBeginningAsync(streamId, resolveLinkTos: true, cancellationToken: ct);

        //Assert
        var events = await enumerable!.ToListAsync(cancellationToken: ct);
        events.Count.ShouldBe(3);

        var position = 0UL;
        foreach (var envelope in events)
        {
            var evnt = envelope.Event as UnitTested;
            evnt.ShouldBeOfType<UnitTested>();
            evnt.TestId.ShouldBe(testId);

            var metadata = envelope.Metadata;
            metadata.EventId.ShouldBeOfType<Uuid>();
            metadata.StreamPosition.ShouldBe(position);
            metadata.AggregatedStreamPosition.ShouldBe(position);

            position++;
        }
    }
}
