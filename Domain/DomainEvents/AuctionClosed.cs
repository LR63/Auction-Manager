using Domain.ValueObjects;

namespace Domain.DomainEvents;

public record AuctionClosed(
    int AuctionId,
    int SellerId,
    int WinnerId,
    Money Price) : IDomainEvent
{
    public int AggregateId => AuctionId;
    public DateTime OccurredAt => DateTime.Now;
}

// We could possibily add the item?