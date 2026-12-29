using Domain.ValueObjects;

namespace Domain.Models;

public class Auction
{
    public Auction(int sellerId, int itemId, Money? currentBid, AuctionDuration? duration,
        TimeProvider? timeProvider = null)
    {
        SellerId = sellerId;
        ItemId = itemId;
        CurrentBid = currentBid is null || currentBid.AmountInUsd < 0 ? new Money(0) : currentBid;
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
    public int SellerId { get; private set; }
    public int ItemId { get; private set; }
    private readonly HashSet<int> _biddersId = [];
    public IReadOnlyCollection<int> BiddersId => _biddersId.AsReadOnly();
    public Money CurrentBid { get; private set; } = new(0);
    public DateTime StartTime { get; private set; }
    public AuctionDuration Duration { get; init; } = null!;

    public AuctionState AuctionState => Duration.GetEndDate(StartTime) <= _timeProvider.GetUtcNow().DateTime
        ? AuctionState.Closed
        : AuctionState.Open;

    public void PlaceBid(int userId, Money amount)
    {
        ArgumentNullException.ThrowIfNull(amount);

        bool isSeller = userId == SellerId;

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

        _biddersId.Add(userId);
        CurrentBid = amount;
    }
}