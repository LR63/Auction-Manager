using Domain.ValueObjects;

namespace Domain.Models;

public class Auction
{
    public Auction(User seller, Money? currentBid, AuctionDuration? duration,
        TimeProvider? timeProvider = null)
    {
        Seller = seller;
        CurrentBid = currentBid ?? new Money(0);
        Duration = duration ?? new AuctionDuration(60);
        _timeProvider = timeProvider ?? TimeProvider.System;
        StartTime = _timeProvider.GetUtcNow().DateTime;
    }

    private Auction()
    {
        // Required by EF core
    }

    private readonly TimeProvider _timeProvider = TimeProvider.System;

    public int Id { get; init; }
    public User Seller { get; private set; } = null!;
    private HashSet<User> _bidders { get; set; } = [];
    public IReadOnlyCollection<User> Bidders => _bidders.AsReadOnly();
    public Money CurrentBid { get; private set; } = new(0);
    private DateTime StartTime { get; }
    private AuctionDuration Duration { get; init; } = null!;

    public AuctionState AuctionState => Duration.GetEndDate(StartTime) <= _timeProvider.GetUtcNow().DateTime
        ? AuctionState.Closed
        : AuctionState.Open;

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