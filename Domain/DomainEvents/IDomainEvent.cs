namespace Domain.DomainEvents;

public interface IDomainEvent
{
    public DateTime OccurredAt { get; }
    public int AggregateId { get; }
}