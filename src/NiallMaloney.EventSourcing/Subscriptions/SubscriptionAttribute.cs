namespace NiallMaloney.EventSourcing.Subscriptions;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public class SubscriptionAttribute(string streamName, CursorFromStream begin = CursorFromStream.Start) : Attribute
{
    public string StreamName { get; } = streamName;

    public CursorFromStream Begin { get; } = begin;
}
