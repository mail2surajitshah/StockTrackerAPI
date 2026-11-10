namespace StockTrackerAPI.Models;

public class Stock_Master
{
    public int Id { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal ChangePercent { get; set; }
    public DateTime Updated_At { get; set; } = DateTime.UtcNow;
    public DateTime Created_At { get; set; } = DateTime.UtcNow;
}

public class StockUpdateDto
{
    public int Id { get; set; }
    public decimal? Price { get; set; }
    public decimal? ChangePercent { get; set; }
    public string? CompanyName { get; set; }
}