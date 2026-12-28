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
    private HashSet<User> _bidders { get; set; } = [];
    public IReadOnlyCollection<User> Bidders => _bidders.AsReadOnly();
    public Money CurrentBid { get; private set; } = new(0);
    public AuctionDuration AuctionDuration { get; init; } = new(60);
    private AuctionState AuctionState { get; set; } = AuctionState.Open;

    public void PlaceBid(User user, Money amount)
    {
        
        if (user.Equals(Seller))
        {
            throw new InvalidOperationException("The seller cannot bid in its own auction.");
        }

        if (amount <= CurrentBid)
        {
            throw new InvalidOperationException("New bids must be strictly greater than the current bid.");
        }

        if (AuctionState != AuctionState.Open)
        {
            throw new InvalidOperationException("The current auction is not open.");
        }
        
        _bidders.Add(user);
        CurrentBid = amount;
    }
}