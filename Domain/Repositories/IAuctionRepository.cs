using Domain.Models;
using Domain.ValueObjects;

namespace Domain.Repositories;

public interface IAuctionRepository
{
    Task<Auction?> GetAuctionByIdAsync(int auctionId);
    Task<IEnumerable<Auction>> GetAllAuctionsAsync();
    Task InsertAuctionAsync(Auction auction);
    Task AddBidToAuctionAsync(int auctionId, Money currentBid, User bidder);
    Task DeleteAuctionAsync(int auctionId);
}