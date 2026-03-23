using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NCMS.Core;
using NCMS.Core.Entities;
using NCMS.Infrastructure.Data;
using System.Security.Claims;

namespace NCMS.API.Controllers;

[ApiController]
[Route("api/garland")]
[Authorize]
public class GarlandController : ControllerBase
{
    private readonly AppDbContext _db;
    public GarlandController(AppDbContext db) => _db = db;

    // GET /api/garland/girls  — active girls with garland totals + balance
    [HttpGet("girls")]
    public async Task<IActionResult> GetGirls()
    {
        var girls = await _db.Girls
            .Where(g => g.IsActive)
            .OrderBy(g => g.Name)
            .Select(g => new
            {
                g.Id,
                g.Name,
                g.ContactNumber,
                totalEarned = _db.GarlandEntries
                    .Where(e => e.GirlId == g.Id)
                    .Sum(e => (decimal?)e.CommissionEarned) ?? 0m,
                totalPaid = _db.GarlandCommissionPayments
                    .Where(p => p.GirlId == g.Id)
                    .Sum(p => (decimal?)p.Amount) ?? 0m
            })
            .ToListAsync();

        var result = girls.Select(g => new
        {
            g.Id, g.Name, g.ContactNumber,
            g.totalEarned, g.totalPaid,
            balance = g.totalEarned - g.totalPaid
        });

        return Ok(result);
    }

    // GET /api/garland/payments?girlId= — payment history
    [HttpGet("payments")]
    public async Task<IActionResult> GetPayments([FromQuery] int? girlId)
    {
        var query = _db.GarlandCommissionPayments.AsQueryable();
        if (girlId.HasValue) query = query.Where(p => p.GirlId == girlId.Value);
        var payments = await query.OrderByDescending(p => p.PaidAt)
            .Select(p => new
            {
                p.Id, p.GirlId,
                girlName = p.Girl.Name,
                p.Amount, p.Notes, p.PaidAt,
                paidBy = p.PaidBy.FullName
            })
            .ToListAsync();
        return Ok(payments);
    }

    // POST /api/garland/pay — record commission payment
    [HttpPost("pay")]
    public async Task<IActionResult> Pay([FromBody] GarlandPayRequest req)
    {
        var userId = int.Parse(User.FindFirstValue("sub") ?? "0");
        var girl = await _db.Girls.FindAsync(req.GirlId);
        if (girl == null) return BadRequest(new { message = "Girl not found" });
        if (req.Amount <= 0) return BadRequest(new { message = "Amount must be > 0" });

        _db.GarlandCommissionPayments.Add(new GarlandCommissionPayment
        {
            GirlId = req.GirlId,
            Amount = req.Amount,
            Notes = req.Notes,
            PaidById = userId
        });
        await _db.SaveChangesAsync();
        return Ok(new { message = "Payment recorded" });
    }

    // GET /api/garland  — history with optional filters
    [HttpGet]
    public async Task<IActionResult> GetHistory(
        [FromQuery] int? girlId,
        [FromQuery] string? from,
        [FromQuery] string? to)
    {
        var query = _db.GarlandEntries.AsQueryable();

        if (girlId.HasValue)
            query = query.Where(e => e.GirlId == girlId.Value);

        if (!string.IsNullOrEmpty(from) && DateTime.TryParse(from, out var fromDate))
            query = query.Where(e => e.CreatedAt >= fromDate.Date);

        if (!string.IsNullOrEmpty(to) && DateTime.TryParse(to, out var toDate))
            query = query.Where(e => e.CreatedAt < toDate.Date.AddDays(1));

        var entries = await query
            .OrderByDescending(e => e.CreatedAt)
            .Select(e => new
            {
                e.Id,
                e.GirlId,
                e.GirlName,
                e.ProductId,
                e.ProductName,
                e.Quantity,
                e.UnitPrice,
                e.TotalValue,
                e.CommissionPercent,
                e.CommissionEarned,
                e.CreatedAt,
                createdBy = e.CreatedBy.FullName
            })
            .ToListAsync();

        // Per-girl summary
        var summary = entries
            .GroupBy(e => new { e.GirlId, e.GirlName })
            .Select(g => new
            {
                g.Key.GirlId,
                g.Key.GirlName,
                totalValue = g.Sum(x => x.TotalValue),
                totalCommission = g.Sum(x => x.CommissionEarned)
            })
            .OrderByDescending(g => g.totalCommission)
            .ToList();

        return Ok(new { entries, summary });
    }

    // POST /api/garland  — add product entries for a girl
    [HttpPost]
    public async Task<IActionResult> AddEntries([FromBody] AddGarlandRequest req)
    {
        var userId = int.Parse(User.FindFirstValue("sub") ?? "0");

        var girl = await _db.Girls.FindAsync(req.GirlId);
        if (girl == null) return BadRequest(new { message = "Girl not found" });

        if (req.Items == null || req.Items.Count == 0)
            return BadRequest(new { message = "Add at least one product" });

        var saved = new List<GarlandEntry>();

        foreach (var item in req.Items)
        {
            var product = await _db.Products.FindAsync(item.ProductId);
            if (product == null) continue;

            var totalValue = item.Quantity * product.Price;
            var commission = totalValue * item.CommissionPercent / 100m;

            var entry = new GarlandEntry
            {
                GirlId = girl.Id,
                GirlName = girl.Name,
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = item.Quantity,
                UnitPrice = product.Price,
                TotalValue = totalValue,
                CommissionPercent = item.CommissionPercent,
                CommissionEarned = commission,
                CreatedById = userId
            };
            _db.GarlandEntries.Add(entry);
            saved.Add(entry);
        }

        await _db.SaveChangesAsync();
        return Ok(new { count = saved.Count, message = "Saved" });
    }

    // DELETE /api/garland/{id}
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var entry = await _db.GarlandEntries.FindAsync(id);
        if (entry == null) return NotFound();
        _db.GarlandEntries.Remove(entry);
        await _db.SaveChangesAsync();
        return Ok();
    }
}

public class AddGarlandRequest
{
    public int GirlId { get; set; }
    public List<GarlandItemRequest> Items { get; set; } = new();
}

public class GarlandItemRequest
{
    public int ProductId { get; set; }
    public decimal Quantity { get; set; } = 1;
    public decimal CommissionPercent { get; set; } = 50;
}

public class GarlandPayRequest
{
    public int GirlId { get; set; }
    public decimal Amount { get; set; }
    public string? Notes { get; set; }
}
