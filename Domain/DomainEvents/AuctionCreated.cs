using Domain.Entities;

namespace Domain.DomainEvents;

public class AuctionCreated
{
    public User Seller { get; }
    public User Bidder { get; }
    
    public AuctionCreated(User seller, User bidder)
    {
        Seller = seller;
        Bidder = bidder;
    }
}