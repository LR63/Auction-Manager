using Domain.ValueObjects;

namespace Domain.DomainEvents;

public record AuctionCreated(
    int AuctionId,
    int SellerId,
    int ItemId,
    Money StartingPrice) : IDomainEvent
{
    public int AggregateId => AuctionId;
    public DateTime OccurredAt => DateTime.Now;
}
// Add AuctionDuration into the primary constructor