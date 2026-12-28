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
        return await context.Auctions.FirstOrDefaultAsync(a => a.Id == auctionId)
        ?? throw new InvalidOperationException($"Auction with ID {auctionId} not found.");
    }
    public async Task<IEnumerable<Auction>> GetAllAuctionsAsync()
    {
        return await context.Auctions.AsNoTracking().ToListAsync();
    }
    public async Task InsertAuctionAsync(Auction auction)
    {
        await context.Auctions.AddAsync(auction);
        await context.SaveChangesAsync();
    }
    public async Task AddBidToAuctionAsync(int auctionId, Money currentBid, User bidder)
    {
        Auction auction = await context.Auctions.Include(a => a.Bidders).FirstOrDefaultAsync(a => a.Id == auctionId)
        ?? throw new InvalidOperationException($"Auction with ID {auctionId} not found.");

        auction.CurrentBid = currentBid;
        auction.Bidders.Add(bidder);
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