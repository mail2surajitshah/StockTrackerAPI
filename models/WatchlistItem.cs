using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StockTrackerAPI.Models;   // adjust to your namespace

[Table("my_watchlist")]
public class WatchlistItem
{
    // Your table lists this column as "is" (probably a typo for "id").
    // If the real column name is different, change it here.
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Column("symbol")]
    [Required, MaxLength(50)]
    public string Symbol { get; set; } = "";

    [Column("name")]
    [Required, MaxLength(150)]
    public string Name { get; set; } = "";

    [Column("price", TypeName = "numeric(18,2)")]
    public decimal? Price { get; set; }

    [Column("quantity")]
    public int? Quantity { get; set; }

    // The column name is spelled "chenge_percent" in your table
    [Column("ChangePercent", TypeName = "numeric(18,2)")]
    public decimal ? ChangePercent { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;
}
