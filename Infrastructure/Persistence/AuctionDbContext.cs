using System.Text.Json;

using Domain.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Infrastructure.Persistence;

public class AuctionDbContext(DbContextOptions<AuctionDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(u => u.ComplexProperty(c => c.Money));
        modelBuilder.Entity<User>(u => u.ComplexProperty(c => c.Email));

        modelBuilder.Entity<Auction>(a =>
        {
            a.ComplexProperty(c => c.Duration);
            a.ComplexProperty(c => c.CurrentBid);

            a.Ignore(c => c.BiddersId);
            a.Property<HashSet<int>>("_biddersId")
                .HasColumnName("BiddersId")
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<HashSet<int>>(v, (JsonSerializerOptions?)null) ?? new HashSet<int>(),
                    new ValueComparer<HashSet<int>>(
                        (l, r) => l == r || (l != null && r != null && l.SetEquals(r)),
                        v => v.Aggregate(0, (hash, id) => hash ^ HashCode.Combine(id)),
                        v => new HashSet<int>(v)));

            a.HasOne<User>()
                .WithMany()
                .HasForeignKey(c => c.SellerId)
                .OnDelete(DeleteBehavior.Restrict);

            a.HasOne<Item>()
                .WithMany()
                .HasForeignKey(c => c.ItemId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Transaction>(t =>
        {
            t.ComplexProperty(c => c.Amount);

            t.HasOne<User>()
                .WithMany()
                .HasForeignKey(c => c.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            t.HasOne<User>()
                .WithMany()
                .HasForeignKey(c => c.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Auction> Auctions { get; set; } = null!;
    public DbSet<Transaction> Transactions { get; set; } = null!;
    public DbSet<Item> Items { get; set; } = null!;
}