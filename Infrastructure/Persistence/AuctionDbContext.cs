using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class AuctionDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Connexion à la base SQLite
        optionsBuilder.UseSqlite("Data Source=../BDD.db");
    }
}