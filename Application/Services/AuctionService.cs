using Domain.Models;
using Domain.Repositories;
using Domain.ValueObjects;

namespace Application.Services;

public class AuctionService(IAuctionRepository repository)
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
    }

    public async Task AddBidToAuctionAsync(int auctionId, Money currentBid, User bidder)
    {
        await repository.AddBidToAuctionAsync(auctionId, currentBid, bidder);
    }

    public async Task DeleteAuctionAsync(int auctionId)
    {
        await repository.DeleteAuctionAsync(auctionId);
    }
}