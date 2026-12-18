using Domain.ValueObjects;

namespace Domain.Models;

public class Auction
{
    public Auction(User seller, Money? currentBid)
    {
        Seller = seller;
        CurrentBid = currentBid ?? new Money(0);
    }

    private Auction()
    {
        // Required by EF core
    }

    public int Id { get; init; }
    public User Seller { get; private set; } = null!;
    public HashSet<User> Bidders { get; private set; } = new();
    public Money CurrentBid { get; set; } = new(0);
    public AuctionDuration AuctionDuration { get; init; } = new(60);
}