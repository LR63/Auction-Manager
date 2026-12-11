namespace Domain.DomainEvents;

public record AuctionCancelled(
    int AuctionId
    ) : IDomainEvent
{
    public int AggregateId => AuctionId;
    public DateTime OccurredAt => DateTime.Now;
}