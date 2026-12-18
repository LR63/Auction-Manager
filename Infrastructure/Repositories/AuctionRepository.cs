using Domain.Models;
using Domain.Repositories;

namespace Infrastructure.Repositories;

public class AuctionRepository(AuctionDbContext context) : IAuctionRepository
{
    public async Task<Auction?> GetAuctionByIdAsync(int auctionId)
    {
        return await context.Products.FirstOrDefaultAsync(a => a.Id == auctionId);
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