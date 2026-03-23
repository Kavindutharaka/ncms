using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NCMS.Core;
using NCMS.Infrastructure.Data;

namespace NCMS.API.Controllers;

[ApiController]
[Route("api/table-report")]
[Authorize(Roles = "Admin")]
public class TableReportController : ControllerBase
{
    private readonly AppDbContext _db;
    public TableReportController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? from, [FromQuery] string? to, [FromQuery] string? table)
    {
        // Auto-cleanup: delete logs older than 30 days
        var cutoff = LkTime.Now.AddDays(-30);
        var old = await _db.TableItemLogs.Where(l => l.LoggedAt < cutoff).ToListAsync();
        if (old.Any()) { _db.TableItemLogs.RemoveRange(old); await _db.SaveChangesAsync(); }

        var query = _db.TableItemLogs.AsQueryable();

        if (!string.IsNullOrEmpty(from) && DateTime.TryParse(from, out var fromDate))
            query = query.Where(l => l.LoggedAt >= fromDate.Date);

        if (!string.IsNullOrEmpty(to) && DateTime.TryParse(to, out var toDate))
            query = query.Where(l => l.LoggedAt < toDate.Date.AddDays(1));

        if (!string.IsNullOrEmpty(table))
            query = query.Where(l => l.TableNumber == table);

        var logs = await query.OrderByDescending(l => l.LoggedAt)
            .Select(l => new {
                l.Id, l.TableNumber, l.ProductName, l.Quantity,
                l.WaiterName, l.OrderId, l.LoggedAt
            }).ToListAsync();

        // Tables for filter dropdown
        var tables = await _db.RestaurantTables
            .Where(t => t.Status != "Maintenance")
            .OrderBy(t => t.TableNumber)
            .Select(t => t.TableNumber)
            .ToListAsync();

        return Ok(new { logs, tables, purged = old.Count });
    }
}
