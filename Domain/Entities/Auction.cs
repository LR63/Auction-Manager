namespace Domain.Entities;

public class Auction(User seller, int currentBid = 0)
{
    public User Seller { get; } = seller;
    public List<User> Bidders { get; } = new();
    public int CurrentBid { get; set; } = currentBid;
    
    // Add the time: time left or total time?
}