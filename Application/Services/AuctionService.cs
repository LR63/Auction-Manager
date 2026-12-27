using Domain.Models;
using Domain.Repositories;
using Domain.ValueObjects;

using Infrastructure.Persistence;

namespace Application.Services;

public class AuctionService(IAuctionRepository repository, AuctionDbContext context)
{
    public Task<Auction?> GetAuctionByIdAsync(int auctionId)
    {
        return repository.GetAuctionByIdAsync(auctionId);
    }

    public Task<IEnumerable<Auction>> GetAllAuctionsAsync()
    {
        return repository.GetAllAuctionsAsync();
    }

    public async Task CreateAuctionAsync(Auction auction)
    {
        await repository.InsertAuctionAsync(auction);
        await context.SaveChangesAsync();
    }

    public async Task AddBidToAuctionAsync(int auctionId, Money currentBid, User bidder)
    {
        await repository.AddBidToAuctionAsync(auctionId, currentBid, bidder);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAuctionAsync(int auctionId)
    {
        await repository.DeleteAuctionAsync(auctionId);
        await context.SaveChangesAsync();
    }
}
