namespace Domain.DomainEvents;

public interface IDomainEvent
{
    public DateTime OccurredAt { get; init; }
    public int AggregateId { get; init; }
}