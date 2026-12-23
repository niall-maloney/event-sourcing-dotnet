# event-sourcing-dotnet

`NiallMaloney.EventSourcing` is a .NET 10 library for storing events in KurrentDB,
rebuilding aggregates from event streams, and subscribing to events.

## Usage

The FatEvents service in [niall-maloney/event-sourcing-patterns-dotnet](https://github.com/niall-maloney/event-sourcing-patterns-dotnet)
shows how to [register the event store and subscribers](https://github.com/niall-maloney/event-sourcing-patterns-dotnet/blob/main/FatEvents/NiallMaloney.FatEvents.Service/Program.cs)
and [handle commands with `AggregateRepository`](https://github.com/niall-maloney/event-sourcing-patterns-dotnet/blob/main/FatEvents/NiallMaloney.FatEvents.Service/Users/Domain/UserHandlers.cs).

Call [`AddEventStore`](src/NiallMaloney.EventSourcing/DependencyInjectionExtensions.cs)
with `KurrentDBClientOptions` and the assemblies containing your `[Event]`-annotated
`IEvent` types. It also registers the hosted
[subscriptions manager](src/NiallMaloney.EventSourcing/Subscriptions/SubscriptionsManager.cs),
so a host needs an `ISubscriptionCursorRepository` even if it has no subscribers.

The [aggregate repository tests](test/NiallMaloney.EventSourcing.IntegrationTests/AggregateRepositoryTests.cs)
use a [Counter](test/NiallMaloney.EventSourcing.Shared/Stubs/Counter.cs) aggregate.
Here, `LoadAggregate` rebuilds the counter from `counters-cntr-1` or returns
an empty counter if the stream doesn't exist. `SaveAggregate` appends the
`CountIncreased` event raised by `Increase`:

```csharp
var counter = await repository.LoadAggregate<Counter>("cntr-1");
counter.Increase(10);
await repository.SaveAggregate(counter);
```

## Local development

Install the .NET 10 SDK. From the repository root, build and run the unit tests
without Docker or KurrentDB:

```sh
dotnet restore
dotnet build --no-restore
dotnet test --project test/NiallMaloney.EventSourcing.UnitTests --no-build
```

### Running the full suite

The [integration tests](test/NiallMaloney.EventSourcing.IntegrationTests/Options.cs)
connect to `localhost:2113` with TLS disabled. Use a local test instance only.
Enable standard projections: the subscription and dead-letter tests wait for
the `$ce-tests` and `$ce-deadletter_tests` category streams.

Start KurrentDB with Docker in a separate terminal. Choose one of these options:

**macOS on Apple silicon (ARM64):** Run [`./eventstore-init.sh`](eventstore-init.sh).
The script uses an experimental ARM64 image for local development rather than
the image used in CI. After stopping the container, restart it with
`docker start -ai kurrentdb-node` instead of rerunning the script.

**To match CI:** Use the image and settings from the
[build workflow](.github/workflows/build.yml):

```sh
docker run --rm -p 127.0.0.1:2113:2113 \
  -e KURRENTDB_CLUSTER_SIZE=1 \
  -e KURRENTDB_RUN_PROJECTIONS=All \
  -e KURRENTDB_START_STANDARD_PROJECTIONS=true \
  -e KURRENTDB_INSECURE=true \
  -e KURRENTDB_ENABLE_ATOM_PUB_OVER_HTTP=true \
  docker.kurrent.io/kurrent-latest/kurrentdb:25.0.1
```

Once KurrentDB is ready, return to the terminal where you built the solution
and run both test projects:

```sh
dotnet test --no-build
```
