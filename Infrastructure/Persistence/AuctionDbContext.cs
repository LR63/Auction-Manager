using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class AuctionDbContext(DbContextOptions<AuctionDbContext> options) : DbContext(options)
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Connexion à la base SQLite
        optionsBuilder.UseSqlite("Data Source=../BDD.db");
    }
}