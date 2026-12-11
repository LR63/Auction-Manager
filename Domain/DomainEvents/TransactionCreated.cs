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
    public DateTime OccurredAt => DateTime.Now;
}