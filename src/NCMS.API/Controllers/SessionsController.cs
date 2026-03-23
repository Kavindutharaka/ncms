using NCMS.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NCMS.Core.Entities;
using NCMS.Infrastructure.Data;
using System.Security.Claims;

namespace NCMS.API.Controllers;

[ApiController]
[Route("api/sessions")]
[Authorize(Roles = "Admin")]
public class SessionsController : ControllerBase
{
    private readonly AppDbContext _db;
    public SessionsController(AppDbContext db) { _db = db; }

    // GET /api/sessions?date=yyyy-MM-dd
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] DateTime? date)
    {
        var d = (date ?? LkTime.Now).Date;
        var nextDay = d.AddDays(1);
        var sessions = await _db.Sessions
            .Include(s => s.StartedBy)
            .Where(s => s.StartedAt >= d && s.StartedAt < nextDay)
            .OrderByDescending(s => s.StartedAt)
            .Select(s => new { s.Id, s.SessionNumber, s.StartedAt, s.EndedAt, s.Status, startedBy = s.StartedBy.FullName })
            .ToListAsync();
        return Ok(sessions);
    }

    // POST /api/sessions  — start a new session
    [HttpPost]
    public async Task<IActionResult> Start()
    {
        var userId = int.Parse(User.FindFirstValue("sub")!);

        var open = await _db.Sessions.FirstOrDefaultAsync(s => s.Status == "Open");
        if (open != null)
            return BadRequest(new { message = "There is already an open session (#" + open.SessionNumber + "). Close it first." });

        var today = LkTime.Now.Date;
        var todayCount = await _db.Sessions.CountAsync(s => s.StartedAt >= today && s.StartedAt < today.AddDays(1));
        var session = new Session
        {
            SessionNumber = LkTime.Now.ToString("yyyy-MM-dd") + "-" + (todayCount + 1).ToString("D3"),
            StartedAt = LkTime.Now,
            StartedById = userId,
            Status = "Open"
        };
        _db.Sessions.Add(session);
        await _db.SaveChangesAsync();
        return Ok(new { session.Id, session.SessionNumber, session.StartedAt });
    }

    // PUT /api/sessions/{id}/end
    [HttpPut("{id}/end")]
    public async Task<IActionResult> End(int id)
    {
        var session = await _db.Sessions.FindAsync(id);
        if (session == null) return NotFound();
        if (session.Status == "Closed") return BadRequest(new { message = "Session already closed." });
        session.Status = "Closed";
        session.EndedAt = LkTime.Now;
        await _db.SaveChangesAsync();
        return Ok(new { message = "Session closed." });
    }

    // GET /api/sessions/{id}  — full detail
    [HttpGet("{id}")]
    public async Task<IActionResult> Detail(int id)
    {
        var session = await _db.Sessions.Include(s => s.StartedBy).FirstOrDefaultAsync(s => s.Id == id);
        if (session == null) return NotFound();

        var from = session.StartedAt;
        var to = session.EndedAt ?? LkTime.Now;

        var bills = await _db.Bills
            .Include(b => b.Payments)
            .Where(b => b.CreatedAt >= from && b.CreatedAt <= to && b.TotalAmount > 0)
            .ToListAsync();

        var quickBills = await _db.QuickBills
            .Include(b => b.Items).Include(b => b.Payments)
            .Where(b => b.CreatedAt >= from && b.CreatedAt <= to)
            .ToListAsync();
        quickBills = quickBills.Where(b => b.Items.Count > 0).ToList();

        var staffBills = await _db.StaffBills
            .Include(b => b.Items).Include(b => b.Payments)
            .Where(b => b.CreatedAt >= from && b.CreatedAt <= to)
            .ToListAsync();
        staffBills = staffBills.Where(b => b.Items.Count > 0).ToList();

        var girlBills = await _db.GirlBills
            .Include(b => b.Girls).ThenInclude(g => g.Girl)
            .Include(b => b.Items).Include(b => b.Payments)
            .Where(b => b.CreatedAt >= from && b.CreatedAt <= to)
            .ToListAsync();
        girlBills = girlBills.Where(b => b.Items.Count > 0).ToList();

        var grns = await _db.GoodsReceivedNotes
            .Include(g => g.Supplier)
            .Include(g => g.Items).ThenInclude(i => i.Product)
            .Where(g => g.CreatedAt >= from && g.CreatedAt <= to)
            .ToListAsync();

        var products = await _db.Products
            .Include(p => p.Category)
            .Where(p => p.CreatedAt >= from && p.CreatedAt <= to)
            .ToListAsync();

        var stockLoans = await _db.StockLoans
            .Where(l => l.OutAt >= from && l.OutAt <= to)
            .OrderBy(l => l.OutAt)
            .ToListAsync();

        // ── Sold Products aggregation ─────────────────────────────────────
        var orderIds = bills.Select(b => b.OrderId).ToList();
        var orderItems = orderIds.Any()
            ? await _db.OrderItems.Include(i => i.Product).Where(i => orderIds.Contains(i.OrderId)).ToListAsync()
            : new List<NCMS.Core.Entities.OrderItem>();

        var soldDict = new Dictionary<string, decimal>();
        foreach (var i in orderItems)                { var k = i.Product?.Name ?? "Unknown"; soldDict[k] = soldDict.GetValueOrDefault(k) + i.Quantity; }
        foreach (var b in quickBills)  foreach (var i in b.Items)  { soldDict[i.ProductName] = soldDict.GetValueOrDefault(i.ProductName) + i.Quantity; }
        foreach (var b in staffBills)  foreach (var i in b.Items)  { soldDict[i.ProductName] = soldDict.GetValueOrDefault(i.ProductName) + i.Quantity; }
        foreach (var b in girlBills)   foreach (var i in b.Items)  { soldDict[i.ProductName] = soldDict.GetValueOrDefault(i.ProductName) + i.Quantity; }
        var soldProducts = soldDict.Select(kv => new { name = kv.Key, qty = kv.Value }).OrderByDescending(x => x.qty).ToList();

        // ── Summary ──────────────────────────────────────────────────────
        decimal billsTotal = bills.Sum(b => b.TotalAmount);
        decimal billsPaid  = bills.Sum(b => b.Payments.Sum(p => p.Amount));
        decimal quickTotal = quickBills.Sum(b => b.Total);
        decimal quickPaid  = quickBills.Sum(b => b.PaidAmount);
        decimal staffTotal = staffBills.Sum(b => b.Items.Sum(i => i.FinalAmount));
        decimal staffPaid  = staffBills.Sum(b => b.Payments.Sum(p => p.Amount));
        decimal girlTotal  = girlBills.Sum(b => b.Total);
        decimal girlPaid   = girlBills.Sum(b => b.PaidAmount);

        var summary = new[]
        {
            new { type = "Bills",       count = bills.Count,       total = billsTotal, paid = billsPaid,  balance = billsTotal - billsPaid },
            new { type = "Quick Bills", count = quickBills.Count,  total = quickTotal, paid = quickPaid,  balance = quickTotal - quickPaid },
            new { type = "Staff Bills", count = staffBills.Count,  total = staffTotal, paid = staffPaid,  balance = staffTotal - staffPaid },
            new { type = "Girl Bills",  count = girlBills.Count,   total = girlTotal,  paid = girlPaid,   balance = girlTotal - girlPaid }
        };

        // ── Payment breakdown ─────────────────────────────────────────────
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

        // COGS: sum of qty × costPrice for all sold items
        var allProductIds = new HashSet<int>();
        foreach (var i in orderItems)               if (i.ProductId.HasValue)  allProductIds.Add(i.ProductId.Value);
        foreach (var b in quickBills) foreach (var i in b.Items) if (i.ProductId.HasValue) allProductIds.Add(i.ProductId.Value);
        foreach (var b in staffBills) foreach (var i in b.Items) allProductIds.Add(i.ProductId);
        foreach (var b in girlBills)  foreach (var i in b.Items) if (i.ProductId.HasValue) allProductIds.Add(i.ProductId.Value);
        var costPriceDict = allProductIds.Any()
            ? await _db.Products.Where(p => allProductIds.Contains(p.Id)).ToDictionaryAsync(p => p.Id, p => p.CostPrice)
            : new Dictionary<int, decimal>();
        decimal totalCost = 0;
        foreach (var i in orderItems)               if (i.ProductId.HasValue && costPriceDict.TryGetValue(i.ProductId.Value, out var cp1)) totalCost += i.Quantity * cp1;
        foreach (var b in quickBills) foreach (var i in b.Items) if (i.ProductId.HasValue && costPriceDict.TryGetValue(i.ProductId.Value, out var cp2)) totalCost += i.Quantity * cp2;
        foreach (var b in staffBills) foreach (var i in b.Items) if (costPriceDict.TryGetValue(i.ProductId, out var cp3)) totalCost += i.Quantity * cp3;
        foreach (var b in girlBills)  foreach (var i in b.Items) if (i.ProductId.HasValue && costPriceDict.TryGetValue(i.ProductId.Value, out var cp4)) totalCost += i.Quantity * cp4;

        decimal profit = totalRevenue - totalCost;

        // ── Open Bills ───────────────────────────────────────────────────
        var openBills = new List<object>();
        foreach (var b in bills.Where(b => b.Status != "Paid" && b.Status != "Cancelled"))
            openBills.Add(new { type = "Bill", billNumber = b.BillNumber, path = "/billing/" + b.OrderId, total = b.TotalAmount, balanceDue = b.TotalAmount - b.Payments.Sum(p => p.Amount), notes = (string?)null });
        foreach (var b in quickBills.Where(b => b.Status != "Paid" && b.Items.Count > 0))
            openBills.Add(new { type = "Quick Bill", billNumber = b.BillNumber, path = "/quick-bills/" + b.Id, total = b.Total, balanceDue = b.BalanceDue, notes = b.Notes });
        foreach (var b in staffBills.Where(b => b.Status != "Paid" && b.Items.Count > 0))
        {
            var sT = b.Items.Sum(i => i.FinalAmount); var sP = b.Payments.Sum(p => p.Amount);
            openBills.Add(new { type = "Staff Bill", billNumber = b.BillNumber, path = "/staff-bills/" + b.Id, total = sT, balanceDue = sT - sP, notes = b.StaffName });
        }
        foreach (var b in girlBills.Where(b => b.Status != "Paid" && b.Items.Count > 0))
            openBills.Add(new { type = "Girl Bill", billNumber = b.BillNumber, path = "/girl-bills/" + b.Id, total = b.Total, balanceDue = b.BalanceDue, notes = string.Join(", ", b.Girls.Select(g => g.Girl?.Name ?? "")) });

        return Ok(new
        {
            session = new { session.Id, session.SessionNumber, session.StartedAt, session.EndedAt, session.Status, startedBy = session.StartedBy.FullName },
            summary,
            totalRevenue,
            totalCost,
            profit,
            paymentBreakdown,
            openBills,
            bills      = bills.Select(b => new {
                b.BillNumber, b.Status, b.TotalAmount, paid = b.Payments.Sum(p => p.Amount), b.CreatedAt,
                paymentMethods = string.Join(", ", b.Payments.Select(p => p.PaymentMethod).Distinct()),
                items = orderItems.Where(i => i.OrderId == b.OrderId)
                    .Select(i => new { productName = i.Product?.Name ?? "?", i.Quantity, finalAmount = i.UnitPrice * i.Quantity })
            }),
            quickBills = quickBills.Select(b => new {
                b.BillNumber, b.Status, total = b.Total, paid = b.PaidAmount, b.Notes, b.CreatedAt,
                paymentMethods = string.Join(", ", b.Payments.Select(p => p.PaymentMethod).Distinct()),
                items = b.Items.Select(i => new { i.ProductName, i.Quantity, i.FinalAmount })
            }),
            staffBills = staffBills.Select(b => new {
                b.BillNumber, b.Status, total = b.Items.Sum(i => i.FinalAmount), paid = b.Payments.Sum(p => p.Amount), b.StaffName, b.CreatedAt,
                paymentMethods = string.Join(", ", b.Payments.Select(p => p.PaymentMethod).Distinct()),
                items = b.Items.Select(i => new { i.ProductName, i.Quantity, i.FinalAmount })
            }),
            girlBills  = girlBills.Select(b => new {
                b.BillNumber, b.Status, total = b.Total, paid = b.PaidAmount, girls = string.Join(", ", b.Girls.Select(g => g.Girl?.Name ?? "")), b.CreatedAt,
                paymentMethods = string.Join(", ", b.Payments.Select(p => p.PaymentMethod).Distinct()),
                items = b.Items.Select(i => new { i.ProductName, i.Quantity, i.FinalAmount })
            }),
            grns         = grns.Select(g => new { g.GrnNumber, supplier = g.Supplier.Name, g.TotalCost, g.ReceivedDate, itemCount = g.Items.Count }),
            products     = products.Select(p => new { p.Name, category = p.Category.Name, p.Price, p.CreatedAt }),
            soldProducts,
            stockLoans   = stockLoans.Select(l => new { l.Id, l.ProductName, l.Quantity, l.PersonName, l.Notes, l.Status, l.OutAt, l.ReturnedAt })
        });
    }
}
