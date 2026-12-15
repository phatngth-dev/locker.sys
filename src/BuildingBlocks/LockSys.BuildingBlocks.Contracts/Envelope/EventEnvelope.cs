using System.Text.Json;

namespace LockSys.BuildingBlocks.Contracts.Envelope;

/// <summary>
/// Subject aggregate identity carried by every event envelope.
/// Ordering inside one aggregate uses <see cref="AggregateVersion"/>
/// plus platform commit order.
/// </summary>
public sealed record AggregateReference(string AggregateType, string AggregateId, long AggregateVersion);

/// <summary>
/// Shared envelope for EVT-01 to EVT-12 and EVT-013 to EVT-018 events,
/// mirroring <c>contracts/events/event-envelope.schema.json</c> (Proposed).
/// Dedup identities stay distinct: <see cref="EventId"/> per appended fact,
/// <see cref="CorrelationId"/> per business attempt.
/// </summary>
public sealed record EventEnvelope(
    string EventId,
    string EventType,
    string? TenantId,
    AggregateReference Aggregate,
    DateTimeOffset OccurredAt,
    DateTimeOffset RecordedAt,
    string CorrelationId,
    string? CausationId,
    int SchemaVersion,
    JsonElement Payload);
