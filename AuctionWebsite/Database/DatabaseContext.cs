using Microsoft.EntityFrameworkCore;

namespace AuctionWebsite.Database;

public class DatabaseContext : DbContext
{
    public DbSet<AuctionEntity> Auctions { get; set; }
    public DbSet<UserEntity> Users { get; set; }
    public DbSet<BidEntity> Bids { get; set; }
    public DbSet<ImageEntity> Image { get; set; }
    public DbSet<CategoryEntity> Categories { get; set; }

    public DatabaseContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AuctionEntityConfig).Assembly);
    }
}