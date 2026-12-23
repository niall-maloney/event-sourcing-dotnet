using System.Collections.Concurrent;

namespace NiallMaloney.EventSourcing.IntegrationTests.Subscribers;

public class TestStore
{
    public Dictionary<string, int> Tests { get; } = [];

    public void Add(string key)
    {
        if (Tests.TryGetValue(key, out var _))
        {
            Tests[key]++;
        }
        else
        {
            Tests.Add(key, 1);
        }
    }
}
