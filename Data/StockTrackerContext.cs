using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using StockTrackerAPI.Models;

namespace StockTrackerAPI.Data;

public class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
{
    public UtcDateTimeConverter() : base(
        v => v.Kind == DateTimeKind.Utc ? v : v.ToUniversalTime(),
        v => DateTime.SpecifyKind(v, DateTimeKind.Utc)) { }
}

public class NullableUtcDateTimeConverter : ValueConverter<DateTime?, DateTime?>
{
    public NullableUtcDateTimeConverter() : base(
        v => v.HasValue
            ? (v.Value.Kind == DateTimeKind.Utc ? v.Value : v.Value.ToUniversalTime())
            : v,
        v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v) { }
}

public class StockTrackerContext : DbContext
{
    public StockTrackerContext(DbContextOptions<StockTrackerContext> options)
        : base(options) { }

    public DbSet<Stock_Master> Stocks => Set<Stock_Master>();
    public DbSet<WatchlistItem> Watchlist { get; set; }

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        builder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        builder.Properties<DateTime?>().HaveConversion<NullableUtcDateTimeConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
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
            entity.Property(x => x.ChangePercent).HasColumnName("changeparcent");
            entity.Property(x => x.Created_At).HasColumnName("created_at");
            entity.Property(x => x.Updated_At).HasColumnName("updated_at");
        });
        modelBuilder.Entity<WatchlistItem>(entity =>
{
    entity.ToTable("my_watchlist", "public");
    entity.HasKey(x => x.Id);

    entity.Property(x => x.Id).HasColumnName("id");
    entity.Property(x => x.Symbol).HasColumnName("symbol");
    entity.Property(x => x.ChangePercent).HasColumnName("changepercent");
    // add every other property the same way
});
    }
}