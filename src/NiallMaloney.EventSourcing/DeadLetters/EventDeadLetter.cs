using NodaTime;

namespace NiallMaloney.EventSourcing.DeadLetters;

public record EventDeadLetter(
    string Id,
    string SubscriberName,
    string SubscriptionStreamId,
    ulong StreamEventNumber,
    object Event,
    EventMetadata Metadata,
    Instant DeadLetteredAt);
