using System.Collections.Concurrent;
using NiallMaloney.EventSourcing.Subscriptions;

namespace NiallMaloney.EventSourcing.Shared.Stubs;

public class InMemoryCursorRepository : ISubscriptionCursorRepository
{
    private readonly ConcurrentDictionary<string, ulong?> _cursors = new();

    private static string GetCursorKey(string subscriberName, string streamName) => $"{subscriberName}-{streamName}";

    public Task<ulong?> GetSubscriptionCursor(string subscriberName, string streamName)
    {
        var cursorKey = GetCursorKey(subscriberName, streamName);
        if (!_cursors.TryGetValue(cursorKey, out var cursor))
        {
            return Task.FromResult((ulong?)null);
        }
        return Task.FromResult(cursor);
    }

    public Task UpsertSubscriptionCursor(string subscriberName, string streamName, ulong position)
    {
        _cursors[GetCursorKey(subscriberName, streamName)] = position;
        return Task.CompletedTask;
    }
}
