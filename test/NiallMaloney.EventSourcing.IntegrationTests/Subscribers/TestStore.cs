using System.Collections.Concurrent;

namespace NiallMaloney.EventSourcing.IntegrationTests.Subscribers;

public class TestStore
{
    public ConcurrentDictionary<string, int> Tests { get; } = [];

    public void Add(string key)
    {
        Tests.AddOrUpdate(key, 1, (_, count) => count + 1);
    }
}
