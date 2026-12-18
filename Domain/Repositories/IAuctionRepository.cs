using Domain.Models;

namespace Domain.Repositories;

public interface IAuctionRepository
{
    Task<Auction?> GetAuctionByIdAsync(int auctionId);
    Task SaveAuctionAsync(Auction auction);
    Task<IEnumerable<Auction>> GetAllAuctionsAsync();
    Task InsertAuctionAsync(Auction auction);
    Task UpdateAuctionAsync(int auctionId, Auction auction);
    Task DeleteAuctionAsync(int auctionId);
}