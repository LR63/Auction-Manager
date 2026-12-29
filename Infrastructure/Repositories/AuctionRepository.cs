using Domain.Models;
using Domain.Repositories;
using Domain.ValueObjects;

using Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AuctionRepository(AuctionDbContext context) : IAuctionRepository
{
    public async Task<Auction?> GetAuctionByIdAsync(int auctionId)
    {
        return await context.Auctions
                   .Include(a => a.Bidders)
                   .Include(a => a.Seller)
                   .FirstOrDefaultAsync(a => a.Id == auctionId)
               ?? throw new InvalidOperationException($"Auction with ID {auctionId} not found.");
    }

    public async Task<IEnumerable<Auction>> GetAllAuctionsAsync()
    {
        return await context.Auctions
            .AsNoTrackingWithIdentityResolution()
            .Include(a => a.Seller)
            .Include(a => a.Bidders)
            .ToListAsync();
    }

    public async Task InsertAuctionAsync(Auction auction)
    {
        await context.Auctions.AddAsync(auction);
        await context.SaveChangesAsync();
    }

    public async Task AddBidToAuctionAsync(int auctionId, Money currentBid, int bidderId)
    {
        User user = await context.Users.FirstOrDefaultAsync(u => u.Id == auctionId)
                    ?? throw new InvalidOperationException($"User with ID {bidderId} not found.");
        Auction auction = await context.Auctions
                              .Include(a => a.Bidders)
                              .Include(a => a.Seller)
                              .FirstOrDefaultAsync(a => a.Id == auctionId)
                          ?? throw new InvalidOperationException($"Auction with ID {auctionId} not found.");

        auction.PlaceBid(user, currentBid);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAuctionAsync(int auctionId)
    {
        Auction auction = await context.Auctions.FirstOrDefaultAsync(a => a.Id == auctionId)
                          ?? throw new InvalidOperationException($"Auction with ID {auctionId} not found.");

        context.Auctions.Remove(auction);
        await context.SaveChangesAsync();
    }
}