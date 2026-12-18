using Domain.ValueObjects;

namespace Domain.Models;

public class Auction(User seller, int currentBid = 0)
{
    public int Id { get; init; }
    public User Seller { get; } = seller;
    public List<User> Bidders { get; } = new();
    public int CurrentBid { get; set; } = currentBid;
    public AuctionDuration AuctionDuration { get; init; } = new();
}