namespace NiallMaloney.EventSourcing.Subscriptions;

[AttributeUsage(AttributeTargets.Class)]
public class SubscriberNameAttribute(string name) : Attribute
{
    public string Name { get; } = name;
}
