
using Microsoft.EntityFrameworkCore;
using StockTrackerAPI.Models;

namespace StockTrackerAPI.Data;

public class StockTrackerContext : DbContext
{
    public StockTrackerContext(
        DbContextOptions<StockTrackerContext> options)
        : base(options) { }

    public DbSet<Stock_Master> Stocks => Set<Stock_Master>();
    public DbSet<WatchlistItem> Watchlist { get; set; }
    // public DbSet<WatchlistItem> Watchlist => Set<my_watchlist>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // base.OnModelCreating(modelBuilder);

        // modelBuilder.Entity<Stock_Master>()
        // .ToTable("stock_master", "public");
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Stock_Master>(entity =>
    {
        entity.ToTable("stock_master", "public");

        entity.HasKey(x => x.Id);

        entity.Property(x => x.Id).HasColumnName("id");
        entity.Property(x => x.Symbol).HasColumnName("symbol");
        entity.Property(x => x.Name).HasColumnName("name");
        entity.Property(x => x.Quantity).HasColumnName("quantity");
        entity.Property(x => x.Price).HasColumnName("price");
        entity.Property(x => x.ChangePercent).HasColumnName("changepercent");
        entity.Property(x => x.ChangePercent).HasColumnName("changepercent");
        entity.Property(x => x.Created_At).HasColumnName("created_at");
        entity.Property(x => x.Updated_At).HasColumnName("updated_at");
    });
        
    }
}
