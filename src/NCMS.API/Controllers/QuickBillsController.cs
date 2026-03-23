using NCMS.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NCMS.Core.DTOs.QuickBills;
using NCMS.Core.Entities;
using NCMS.Infrastructure.Data;

namespace NCMS.API.Controllers;

[ApiController]
[Route("api/quick-bills")]
[Authorize]
public class QuickBillsController : ControllerBase
{
    private readonly AppDbContext _db;
    public QuickBillsController(AppDbContext db) { _db = db; }

    private QuickBillDto Map(QuickBill b) => new QuickBillDto
    {
        Id = b.Id,
        BillNumber = b.BillNumber,
        Notes = b.Notes,
        ServiceChargeAmount = b.ServiceChargeAmount,
        Status = b.Status,
        CreatedAt = b.CreatedAt,
        Items = b.Items.Select(i => new QuickBillItemDto
        {
            Id = i.Id,
            ProductId = i.ProductId,
            IsPackageHeader = i.IsPackageHeader,
            PackageId = i.PackageId,
            ProductName = i.ProductName,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice,
            DiscountPercent = i.DiscountPercent,
            Notes = i.Notes,
            LineTotal = i.LineTotal,
            DiscountAmount = i.DiscountAmount,
            FinalAmount = i.FinalAmount
        }).ToList(),
        Payments = b.Payments.Select(p => new QuickBillPaymentDto
        {
            Id = p.Id,
            PaymentMethod = p.PaymentMethod,
            Amount = p.Amount,
            Reference = p.Reference,
            PaidAt = p.PaidAt
        }).ToList(),
        SubTotal = b.SubTotal,
        TotalDiscount = b.TotalDiscount,
        Total = b.Total,
        PaidAmount = b.PaidAmount,
        BalanceDue = b.BalanceDue
    };

    private async Task<QuickBill?> LoadFull(int id) =>
        await _db.QuickBills
            .Include(b => b.Items)
            .Include(b => b.Payments)
            .FirstOrDefaultAsync(b => b.Id == id);

    // GET /api/quick-bills
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var bills = await _db.QuickBills
            .Include(b => b.Items)
            .Include(b => b.Payments)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
        return Ok(bills.Select(Map));
    }

    // GET /api/quick-bills/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var bill = await LoadFull(id);
        return bill == null ? NotFound() : Ok(Map(bill));
    }

    // POST /api/quick-bills
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateQuickBillRequest req)
    {
        if (!await _db.Sessions.AnyAsync(s => s.Status == "Open"))
            return BadRequest(new { message = "No active session. Please start a session first." });

        // Reuse the latest Open bill if it has no items and zero service charge (avoid orphan empty bills)
        var latestOpen = await _db.QuickBills
            .Include(b => b.Items)
            .Include(b => b.Payments)
            .Where(b => b.Status == "Open")
            .OrderByDescending(b => b.CreatedAt)
            .FirstOrDefaultAsync();
        if (latestOpen != null && !latestOpen.Items.Any() && latestOpen.ServiceChargeAmount == 0)
            return Ok(Map(latestOpen));

        var today = LkTime.Now;
        var prefix = "QB-" + today.ToString("yyyyMMdd");
        var count = await _db.QuickBills.CountAsync(b => b.BillNumber.StartsWith(prefix));
        var bill = new QuickBill
        {
            BillNumber = prefix + "-" + (count + 1).ToString("D3"),
            Notes = req.Notes
        };
        _db.QuickBills.Add(bill);
        await _db.SaveChangesAsync();
        var full = await LoadFull(bill.Id);
        return Ok(Map(full!));
    }

    // POST /api/quick-bills/{id}/items
    [HttpPost("{id}/items")]
    public async Task<IActionResult> AddItem(int id, [FromBody] AddQuickBillItemRequest req)
    {
        var bill = await LoadFull(id);
        if (bill == null) return NotFound();
        if (bill.Status == "Paid") return BadRequest(new { message = "Bill is already paid" });

        var product = await _db.Products.FindAsync(req.ProductId);
        if (product == null) return NotFound(new { message = "Product not found" });

        _db.QuickBillItems.Add(new QuickBillItem
        {
            QuickBillId = id,
            ProductId = product.Id,
            ProductName = product.Name,
            Quantity = req.Quantity,
            UnitPrice = product.Price,
            DiscountPercent = req.DiscountPercent,
            Notes = req.Notes
            // SC intentionally omitted — always 0% on quick bills
        });
        await _db.SaveChangesAsync();
        return Ok(Map((await LoadFull(id))!));
    }

    // DELETE /api/quick-bills/{id}/items/{itemId}
    [HttpDelete("{id}/items/{itemId}")]
    public async Task<IActionResult> RemoveItem(int id, int itemId)
    {
        var bill = await _db.QuickBills.FindAsync(id);
        if (bill == null) return NotFound();
        if (bill.Status == "Paid") return BadRequest(new { message = "Bill is already paid" });

        var item = await _db.QuickBillItems.FirstOrDefaultAsync(i => i.Id == itemId && i.QuickBillId == id);
        if (item == null) return NotFound();
        _db.QuickBillItems.Remove(item);
        await _db.SaveChangesAsync();
        return Ok(Map((await LoadFull(id))!));
    }

    // PUT /api/quick-bills/{id}/sc
    [HttpPut("{id}/sc")]
    public async Task<IActionResult> UpdateSc(int id, [FromBody] UpdateQuickBillScRequest req)
    {
        var bill = await LoadFull(id);
        if (bill == null) return NotFound();
        if (bill.Status == "Paid") return BadRequest(new { message = "Bill is already paid" });
        bill.ServiceChargeAmount = req.ServiceChargeAmount;
        await _db.SaveChangesAsync();
        return Ok(Map((await LoadFull(id))!));
    }

    // POST /api/quick-bills/{id}/add-package
    [HttpPost("{id}/add-package")]
    public async Task<IActionResult> AddPackage(int id, [FromBody] AddQuickBillPackageRequest req)
    {
        var bill = await LoadFull(id);
        if (bill == null) return NotFound();
        if (bill.Status == "Paid") return BadRequest(new { message = "Bill is already paid" });

        var pkg = await _db.Packages
            .Include(p => p.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(p => p.Id == req.PackageId);
        if (pkg == null) return NotFound(new { message = "Package not found" });

        // Header line — package name at package price, qty 1
        _db.QuickBillItems.Add(new QuickBillItem
        {
            QuickBillId = id,
            IsPackageHeader = true,
            PackageId = pkg.Id,
            ProductName = pkg.Name,
            Quantity = 1,
            UnitPrice = pkg.Price,
            DiscountPercent = 0
        });

        // Product lines — price Rs.0, all required + chosen optional
        var optionalIds = req.SelectedOptionalItemIds ?? new List<int>();
        foreach (var item in pkg.Items)
        {
            if (item.IsOptional && !optionalIds.Contains(item.Id)) continue;
            _db.QuickBillItems.Add(new QuickBillItem
            {
                QuickBillId = id,
                IsPackageHeader = false,
                PackageId = pkg.Id,
                ProductId = item.ProductId,
                ProductName = item.Product.Name,
                Quantity = item.Quantity,
                UnitPrice = 0,
                DiscountPercent = 0
            });
        }

        await _db.SaveChangesAsync();
        return Ok(Map((await LoadFull(id))!));
    }

    // POST /api/quick-bills/{id}/payments
    [HttpPost("{id}/payments")]
    public async Task<IActionResult> AddPayment(int id, [FromBody] AddQuickBillPaymentRequest req)
    {
        var bill = await LoadFull(id);
        if (bill == null) return NotFound();
        if (bill.Status == "Paid") return BadRequest(new { message = "Bill is already paid" });

        if (req.PaymentMethod == "Credit" && !req.CreditCustomerId.HasValue)
            return BadRequest(new { message = "Select a customer for credit payment" });

        _db.QuickBillPayments.Add(new QuickBillPayment
        {
            QuickBillId = id,
            PaymentMethod = req.PaymentMethod,
            Amount = req.Amount,
            Reference = req.Reference
        });

        if (req.PaymentMethod == "Credit" && req.CreditCustomerId.HasValue)
        {
            var userId = int.Parse(User.FindFirst("sub")!.Value);
            _db.CustomerCreditTransactions.Add(new CustomerCreditTransaction
            {
                CustomerId = req.CreditCustomerId.Value,
                Type = "Credit",
                Amount = req.Amount,
                Notes = $"Quick Bill {bill.BillNumber}",
                CreatedById = userId
            });
        }
        await _db.SaveChangesAsync();

        var full = await LoadFull(id);
        if (full!.PaidAmount >= full.Total && full.Total > 0)
        {
            full.Status = "Paid";

            // Deduct stock for all items (skip package headers which have no ProductId)
            foreach (var item in full.Items.Where(i => i.ProductId.HasValue))
            {
                var stock = await _db.StockLevels.FirstOrDefaultAsync(s => s.ProductId == item.ProductId!.Value);
                if (stock != null)
                {
                    stock.CurrentStock -= item.Quantity;
                    stock.LastUpdated = LkTime.Now;
                }
            }

            await _db.SaveChangesAsync();
            full = await LoadFull(id);
        }
        return Ok(Map(full!));
    }
}
