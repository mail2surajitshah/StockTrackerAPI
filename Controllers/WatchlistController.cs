using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockTrackerAPI.Data;     // adjust: where your DbContext lives
using StockTrackerAPI.Models;   // adjust: where WatchlistItem lives

namespace StockTrackerAPI.Controllers;

public record AddWatchlistRequest(
    string Symbol,
    string Name,
    decimal? Price,
    int? Quantity,
    decimal? ChangePercent);

[ApiController]
[Route("api/[controller]")]
public class WatchlistController : ControllerBase
{
    private readonly StockTrackerContext _db;   // adjust to your DbContext class name

    // public WatchlistController(StockTrackerContext db) => _db = db;
public WatchlistController(StockTrackerContext db)
    {
        _db = db;
    }
    // GET /api/watchlist
    [HttpGet]
    public async Task<ActionResult<IEnumerable<WatchlistItem>>> GetAll() =>
        await _db.Watchlist
            .AsNoTracking()
            .OrderByDescending(w => w.CreatedAt)
            .ToListAsync();

    // POST /api/watchlist
    [HttpPost]
    public async Task<ActionResult<WatchlistItem>> Add(AddWatchlistRequest request)
    {
        var symbol = request.Symbol?.Trim().ToUpperInvariant();
        var name = request.Name?.Trim();

        if (string.IsNullOrEmpty(symbol) || symbol.Length > 50)
            return BadRequest("Symbol is required (max 50 characters).");
        if (string.IsNullOrEmpty(name) || name.Length > 150)
            return BadRequest("Name is required (max 150 characters).");

        if (await _db.Watchlist.AnyAsync(w => w.Symbol == symbol))
            return Conflict($"{symbol} is already in the watchlist.");

        var item = new WatchlistItem
        {
            Symbol = symbol,
            Name = name,
            Price = request.Price,
            Quantity = request.Quantity,
            ChangePercent = request.ChangePercent,
            CreatedAt = DateTime.Now      // column is datetime, not datetimeoffset
        };

        _db.Watchlist.Add(item);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { id = item.Id }, item);
    }

    // DELETE /api/watchlist/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remove(int id)
    {
        var item = await _db.Watchlist.FindAsync(id);
        if (item is null) return NotFound();

        _db.Watchlist.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}