using Domain.Models;

using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class AuctionDbContext(DbContextOptions<AuctionDbContext> options) : DbContext(options)
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Connexion à la base SQLite
        optionsBuilder.UseSqlite("Data Source=../BDD.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(u => u.ComplexProperty(c => c.Money));
        modelBuilder.Entity<User>(u => u.ComplexProperty(c => c.Email));

        modelBuilder.Entity<Auction>(a =>
        {
            a.ComplexProperty(c => c.Duration);
            a.ComplexProperty(c => c.CurrentBid);

            a.Navigation(c => c.Bidders)
                .HasField("_bidders")
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            a.HasMany(c => c.Bidders)
                .WithMany()
                .UsingEntity("AuctionBidders");
        });

        modelBuilder.Entity<Transaction>(t => t.ComplexProperty(c => c.Amount));
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Auction> Auctions { get; set; } = null!;
    public DbSet<Transaction> Transactions { get; set; } = null!;
    public DbSet<Item> Items { get; set; } = null!;
}