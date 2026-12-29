using Domain.Models;
using Domain.Repositories;
using Domain.ValueObjects;

namespace Application.Services;

public class AuctionService(IAuctionRepository auctionRepository, IUserRepository userRepository)
{
    public Task<Auction?> GetAuctionByIdAsync(int auctionId)
    {
        return auctionRepository.GetAuctionByIdAsync(auctionId);
    }

    public Task<IEnumerable<Auction>> GetAllAuctionsAsync()
    {
        return auctionRepository.GetAllAuctionsAsync();
    }

    public async Task CreateAuctionAsync(Auction auction)
    {
        await auctionRepository.InsertAuctionAsync(auction);
    }

    public async Task PlaceBidAsync(int auctionId, Money bidAmount, int bidderId)
    {
        _ = await userRepository.GetUserByIdAsync(bidderId)
                    ?? throw new InvalidOperationException($"User with ID {bidderId} not found.");
        Auction auction = await auctionRepository.GetAuctionByIdAsync(auctionId)
                          ?? throw new InvalidOperationException($"Auction with ID {auctionId} not found.");

        auction.PlaceBid(bidderId, bidAmount);
        await auctionRepository.UpdateAuctionAsync(auction);
    }

    public async Task DeleteAuctionAsync(int auctionId)
    {
        await auctionRepository.DeleteAuctionAsync(auctionId);
    }
}