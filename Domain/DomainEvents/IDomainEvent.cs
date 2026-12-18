namespace Domain.DomainEvents;

public interface IDomainEvent
{
    DateTime OccurredAt { get; }
    int AggregateId { get; }
}