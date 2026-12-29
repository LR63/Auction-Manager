using Domain.Models;
using Domain.ValueObjects;

using Microsoft.Extensions.Time.Testing;

namespace Tests.Domain;

public class ModelsTests
{
    // -------------------- Auction ---------------------
    [Fact]
    public void TestAuction1()
    {
        // Tests that the auction closes once the time is over
        var fakeTimeProvider = new FakeTimeProvider();
        Auction auction = new(
            new User("TestUser", new Email("test@mail.com")),
            new Item("Test"),
            new Money(5),
            new AuctionDuration(5),
            fakeTimeProvider);
        Assert.Equal(AuctionState.Open, auction.AuctionState);
        fakeTimeProvider.Advance(TimeSpan.FromMinutes(5));
        Assert.Equal(AuctionState.Closed, auction.AuctionState);
    }
    [Fact]
    public void TestAuction2()
    {
        // Tests that the auction cannot start with a negative bid
        Auction auction = new(
            new User("TestUser", new Email("test@mail.com")),
            new Item("Test"),
            new Money(-5),
            new AuctionDuration(5));
        Assert.Equal(0, auction.CurrentBid.AmountInUsd);
    }
}