using Domain.Repositories;
using Domain.Models;

namespace Infrastructure.Repositories;

public class AuctionRepository : IAuctionRepository
{
    public Task<Auction?> GetAuctionByIdAsync(int auctionId)
    {
        return Task.FromResult<Auction?>(null);
        // TODO
    }
    public Task SaveAuctionAsync(Auction auction)
    {
        return Task.CompletedTask;
        // TODO
    }
    public Task<IEnumerable<Auction>> GetAllAuctionsAsync()
    {
        return Task.FromResult<IEnumerable<Auction>>([]);
        // TODO
    }
    public Task InsertAuctionAsync(Auction auction)
    {
        return Task.CompletedTask;
        // TODO
    }
    public Task UpdateAuctionAsync(int auctionId, Auction auction)
    {
        return Task.CompletedTask;
        // TODO
    }
    public Task DeleteAuctionAsync(int auctionId)
    {
        return Task.CompletedTask;
        // TODO
    }
}