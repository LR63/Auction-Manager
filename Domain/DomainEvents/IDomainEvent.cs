namespace Domain.DomainEvents;

public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
    int AggregateId { get; }
}