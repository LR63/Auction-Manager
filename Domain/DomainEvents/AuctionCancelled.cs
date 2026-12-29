namespace Domain.DomainEvents;

public record AuctionCancelled(
    int AuctionId
    ) : IDomainEvent
{
    public int AggregateId => AuctionId;
    public DateTimeOffset OccurredAt => DateTimeOffset.UtcNow;
}