using Microsoft.EntityFrameworkCore;
using STMarket.Server.Models;

namespace STMarket.Server.Data;

public class MarketDbContext : DbContext
{
    public MarketDbContext(
        DbContextOptions<MarketDbContext> options)
        : base(options)
    {
    }

    public DbSet<PriceSnapshot> PriceSnapshots { get; set; }

    public DbSet<CollectorState> CollectorStates { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PriceSnapshot>()
            .HasIndex(x => new { x.ItemId, x.RecordedAt });
    }
}