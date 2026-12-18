using Domain.ValueObjects;

namespace Domain.Models;

public class Auction(User seller, Money? currentBid)
{
    public int Id { get; init; }
    public User Seller { get; } = seller;
    public List<User> Bidders { get; } = new();
    public Money CurrentBid { get; set; } = currentBid ?? new Money(0);
    public AuctionDuration AuctionDuration { get; init; } = new();
}