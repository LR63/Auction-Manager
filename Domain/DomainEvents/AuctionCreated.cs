using Domain.ValueObjects;

namespace Domain.DomainEvents;

public record AuctionCreated(
    int AuctionId,
    int SellerId,
    int ItemId,
    AuctionDuration Duration,
    Money StartingPrice) : IDomainEvent
{
    public int AggregateId => AuctionId;
    public DateTimeOffset OccurredAt => DateTimeOffset.UtcNow;
}