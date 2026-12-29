using Domain.ValueObjects;

namespace Domain.DomainEvents;

public record AuctionClosed(
    int AuctionId,
    int SellerId,
    int? WinnerId,
    Money Price) : IDomainEvent
{
    public int AggregateId => AuctionId;
    public DateTimeOffset OccurredAt => DateTimeOffset.UtcNow;
}

// We could possibily add the item?