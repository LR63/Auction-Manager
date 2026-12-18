using Domain.Models;
using Domain.Repositories;
using Domain.ValueObjects;

namespace Infrastructure.Repositories;

public class AuctionRepository(AuctionDbContext context) : IAuctionRepository
{
    public async Task<Auction?> GetAuctionByIdAsync(int auctionId)
    {
        return await context.Products.FirstOrDefaultAsync(a => a.Id == auctionId);
    }
    public async Task<IEnumerable<Auction>> GetAllAuctionsAsync()
    {
        return await context.Products.AsNoTracking().ToListAsync();
    }
    public async Task InsertAuctionAsync(Auction auction)
    {
        await context.Products.AddAsync(auction);
    }
    public async Task UpdateAuctionAsync(int auctionId, Money currentBid, User bidder)
    {
        await context.Products.Where(a => a.Id == auctionId).ExecuteUpdateAsync(a => a
            .SetProperty(a => a.CurrentBid, currentBid.AmountInCurrency)
            .SetProperty(a => a.Bidders, a.Bidders.Append(bidder)));
    }
    public Task DeleteAuctionAsync(int auctionId)
    {
        return Task.CompletedTask;
        // TODO
    }
}