using Domain.ValueObjects;

namespace Domain.DomainEvents;

public record AuctionCreated(int SellerId, int ItemId, Money StartingPrice)
{
    public int AuctionId { get; init; }
    public DateTime CreatedAt { get; } = DateTime.UtcNow;
    
    // Add AuctionDuration into the primary constructor
}