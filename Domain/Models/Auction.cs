using Domain.ValueObjects;

namespace Domain.Models;

public class Auction
{
    public Auction(User seller, Item product, Money? currentBid, AuctionDuration? duration,
        TimeProvider? timeProvider = null)
    {
        Seller = seller;
        Product = product;
        CurrentBid = currentBid is null || currentBid.AmountInUsd<0 ? new Money(0) : currentBid;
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
    public Item Product { get; private set; } = null!;
    private readonly HashSet<User> _bidders = [];
    public IReadOnlyCollection<User> Bidders => _bidders.AsReadOnly();
    public Money CurrentBid { get; private set; } = new(0);
    public DateTime StartTime { get; private set; }
    public AuctionDuration Duration { get; init; } = null!;

    public AuctionState AuctionState => Duration.GetEndDate(StartTime) <= _timeProvider.GetUtcNow().DateTime
        ? AuctionState.Closed
        : AuctionState.Open;

    public void PlaceBid(User user, Money amount)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentNullException.ThrowIfNull(amount);
        
        bool isSeller = user.Id != 0 && Seller.Id != 0
            ? user.Id == Seller.Id
            : ReferenceEquals(user, Seller);
        
        if (isSeller)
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