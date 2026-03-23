using NCMS.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NCMS.Infrastructure.Data;

namespace NCMS.API.Controllers;

[ApiController]
[Route("api/day-end")]
[Authorize(Roles = "Admin")]
public class DayEndController : ControllerBase
{
    private readonly AppDbContext _db;
    public DayEndController(AppDbContext db) { _db = db; }

    [HttpGet]
    public async Task<IActionResult> GetSummary([FromQuery] DateTime? date)
    {
        var d = (date ?? LkTime.Now).Date;
        var nextDay = d.AddDays(1);

        // ── Regular Bills ─────────────────────────────────────────────
        var bills = await _db.Bills
            .Include(b => b.Payments)
            .Where(b => b.CreatedAt >= d && b.CreatedAt < nextDay)
            .ToListAsync();

        // ── Quick Bills ────────────────────────────────────────────────
        var quickBills = await _db.QuickBills
            .Include(b => b.Items)
            .Include(b => b.Payments)
            .Where(b => b.CreatedAt >= d && b.CreatedAt < nextDay)
            .ToListAsync();

        // ── Staff Bills ────────────────────────────────────────────────
        var staffBills = await _db.StaffBills
            .Include(b => b.Items)
            .Include(b => b.Payments)
            .Where(b => b.CreatedAt >= d && b.CreatedAt < nextDay)
            .ToListAsync();

        // ── Girl Bills ─────────────────────────────────────────────────
        var girlBills = await _db.GirlBills
            .Include(b => b.Girls).ThenInclude(g => g.Girl)
            .Include(b => b.Items)
            .Include(b => b.Payments)
            .Where(b => b.CreatedAt >= d && b.CreatedAt < nextDay)
            .ToListAsync();

        // ── Summary per type ──────────────────────────────────────────
        decimal billsTotal    = bills.Sum(b => b.TotalAmount);
        decimal billsPaid     = bills.Sum(b => b.Payments.Sum(p => p.Amount));
        decimal quickTotal    = quickBills.Sum(b => b.Total);
        decimal quickPaid     = quickBills.Sum(b => b.PaidAmount);
        decimal staffTotal    = staffBills.Sum(b => b.Items.Sum(i => i.FinalAmount));
        decimal staffPaid     = staffBills.Sum(b => b.Payments.Sum(p => p.Amount));
        decimal girlTotal     = girlBills.Sum(b => b.Total);
        decimal girlPaid      = girlBills.Sum(b => b.PaidAmount);

        var summary = new[]
        {
            new { type = "Bills",        count = bills.Count,       total = billsTotal, paid = billsPaid,  balance = billsTotal - billsPaid },
            new { type = "Quick Bills",  count = quickBills.Count,  total = quickTotal, paid = quickPaid,  balance = quickTotal - quickPaid },
            new { type = "Staff Bills",  count = staffBills.Count,  total = staffTotal, paid = staffPaid,  balance = staffTotal - staffPaid },
            new { type = "Girl Bills",   count = girlBills.Count,   total = girlTotal,  paid = girlPaid,   balance = girlTotal - girlPaid }
        };

        // ── Payment method breakdown (all types) ─────────────────────
        var allPayments = new List<(string method, decimal amount)>();
        allPayments.AddRange(bills.SelectMany(b => b.Payments).Select(p => (p.PaymentMethod, p.Amount)));
        allPayments.AddRange(quickBills.SelectMany(b => b.Payments).Select(p => (p.PaymentMethod, p.Amount)));
        allPayments.AddRange(staffBills.SelectMany(b => b.Payments).Select(p => (p.PaymentMethod, p.Amount)));
        allPayments.AddRange(girlBills.SelectMany(b => b.Payments).Select(p => (p.PaymentMethod, p.Amount)));

        var paymentBreakdown = allPayments
            .GroupBy(p => p.method)
            .Select(g => new { method = g.Key, amount = g.Sum(x => x.amount) })
            .OrderByDescending(x => x.amount)
            .ToList();

        decimal totalRevenue = allPayments.Sum(p => p.amount);

        // ── Open / Unfinished Bills ────────────────────────────────────
        var openBills = new List<object>();

        foreach (var b in bills.Where(b => b.Status != "Paid" && b.Status != "Cancelled"))
            openBills.Add(new { type = "Bill", billNumber = b.BillNumber, id = b.Id, path = "/billing/" + b.OrderId, total = b.TotalAmount, balanceDue = b.TotalAmount - b.Payments.Sum(p => p.Amount) });

        foreach (var b in quickBills.Where(b => b.Status != "Paid" && b.Items.Count > 0))
            openBills.Add(new { type = "Quick Bill", billNumber = b.BillNumber, id = b.Id, path = "/quick-bills/" + b.Id, total = b.Total, balanceDue = b.BalanceDue });

        foreach (var b in staffBills.Where(b => b.Status != "Paid" && b.Items.Count > 0))
        {
            var sTotal = b.Items.Sum(i => i.FinalAmount);
            var sPaid  = b.Payments.Sum(p => p.Amount);
            openBills.Add(new { type = "Staff Bill", billNumber = b.BillNumber, id = b.Id, path = "/staff-bills/" + b.Id, notes = b.StaffName, total = sTotal, balanceDue = sTotal - sPaid });
        }

        foreach (var b in girlBills.Where(b => b.Status != "Paid" && b.Items.Count > 0))
        {
            var girlNames = string.Join(", ", b.Girls.Select(g => g.Girl?.Name ?? ""));
            openBills.Add(new { type = "Girl Bill", billNumber = b.BillNumber, id = b.Id, path = "/girl-bills/" + b.Id, total = b.Total, balanceDue = b.BalanceDue, notes = girlNames });
        }

        return Ok(new
        {
            date = d.ToString("yyyy-MM-dd"),
            summary,
            totalRevenue,
            paymentBreakdown,
            openBills
        });
    }
}
