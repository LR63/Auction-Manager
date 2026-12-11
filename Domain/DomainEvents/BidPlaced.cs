using Domain.ValueObjects;

namespace Domain.DomainEvents;

public record BidPlaced(
    int AuctionId,
    int BidderId,
    Money Amount) : IDomainEvent
{
    public int AggregateId => AuctionId;
    public DateTime OccurredAt => DateTime.Now;
}