using Domain.ValueObjects;

namespace Domain.DomainEvents;

public record TransactionCreated(
    int TransactionId,
    int SenderId,
    int ReceiverId,
    Money Amount
) : IDomainEvent
{
    public int AggregateId => TransactionId;
    public DateTimeOffset OccurredAt => DateTimeOffset.UtcNow;
}