using NCMS.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NCMS.Core.DTOs.Girls;
using NCMS.Core.Entities;
using NCMS.Infrastructure.Data;

namespace NCMS.API.Controllers;

[ApiController]
[Route("api/girl-bills")]
[Authorize]
public class GirlBillsController : ControllerBase
{
    private readonly AppDbContext _db;
    public GirlBillsController(AppDbContext db) { _db = db; }

    private GirlBillDto Map(GirlBill b)
    {
        var girls = b.Girls.Select(g => new GirlBillGirlDto
        {
            Id = g.Id,
            GirlId = g.GirlId,
            GirlName = g.Girl?.Name ?? string.Empty,
            CommissionPercent = g.Girl?.CommissionPercent ?? 0
        }).ToList();

        var items = b.Items.Select(i => new GirlBillItemDto
        {
            Id = i.Id,
            ProductId = i.ProductId,
            IsPackageHeader = i.IsPackageHeader,
            PackageId = i.PackageId,
            ProductName = i.ProductName,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice,
            DiscountPercent = i.DiscountPercent,
            HasServiceCharge = i.HasServiceCharge,
            ServiceChargePercent = i.ServiceChargePercent,
            Notes = i.Notes,
            LineTotal = i.LineTotal,
            DiscountAmount = i.DiscountAmount,
            FinalAmount = i.FinalAmount,
            ScLineTotal = i.ScLineTotal
        }).ToList();

        var payments = b.Payments.Select(p => new GirlBillPaymentDto
        {
            Id = p.Id,
            PaymentMethod = p.PaymentMethod,
            Amount = p.Amount,
            Reference = p.Reference,
            PaidAt = p.PaidAt
        }).ToList();

        // Commission breakdown per girl
        var scTotal = items.Where(i => i.HasServiceCharge).Sum(i => i.FinalAmount);
        var commBreakdown = girls.Select(g => new GirlCommissionBreakdownDto
        {
            GirlId = g.GirlId,
            GirlName = g.GirlName,
            CommissionPercent = g.CommissionPercent,
            ScTotal = scTotal,
            CommissionEarned = scTotal * g.CommissionPercent / 100m
        }).ToList();

        return new GirlBillDto
        {
            Id = b.Id,
            BillNumber = b.BillNumber,
            Status = b.Status,
            CreatedAt = b.CreatedAt,
            Girls = girls,
            Items = items,
            Payments = payments,
            SubTotal = b.SubTotal,
            TotalDiscount = b.TotalDiscount,
            Total = b.Total,
            PaidAmount = b.PaidAmount,
            BalanceDue = b.BalanceDue,
            CommissionBreakdown = commBreakdown
        };
    }

    private async Task<GirlBill?> LoadFull(int id)
    {
        return await _db.GirlBills
            .Include(b => b.Girls).ThenInclude(g => g.Girl)
            .Include(b => b.Items)
            .Include(b => b.Payments)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    // GET /api/girl-bills
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var bills = await _db.GirlBills
            .Include(b => b.Girls).ThenInclude(g => g.Girl)
            .Include(b => b.Items)
            .Include(b => b.Payments)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
        return Ok(bills.Select(Map));
    }

    // GET /api/girl-bills/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var bill = await LoadFull(id);
        if (bill == null) return NotFound();
        return Ok(Map(bill));
    }

    // POST /api/girl-bills
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateGirlBillRequest req)
    {
        if (!await _db.Sessions.AnyAsync(s => s.Status == "Open"))
            return BadRequest(new { message = "No active session. Please start a session first." });

        if (req.GirlIds == null || req.GirlIds.Count == 0)
            return BadRequest(new { message = "Select at least one girl" });

        var girls = await _db.Girls.Where(g => req.GirlIds.Contains(g.Id) && g.IsActive).ToListAsync();
        if (girls.Count == 0)
            return BadRequest(new { message = "No valid girls found" });

        // Generate bill number
        var today = LkTime.Now;
        var prefix = "GB-" + today.ToString("yyyyMMdd");
        var count = await _db.GirlBills.CountAsync(b => b.BillNumber.StartsWith(prefix));
        var billNumber = prefix + "-" + (count + 1).ToString("D3");

        var bill = new GirlBill { BillNumber = billNumber };
        foreach (var g in girls)
            bill.Girls.Add(new GirlBillGirl { GirlId = g.Id });

        _db.GirlBills.Add(bill);
        await _db.SaveChangesAsync();

        var full = await LoadFull(bill.Id);
        return Ok(Map(full!));
    }

    // POST /api/girl-bills/{id}/items
    [HttpPost("{id}/items")]
    public async Task<IActionResult> AddItem(int id, [FromBody] AddGirlBillItemRequest req)
    {
        var bill = await LoadFull(id);
        if (bill == null) return NotFound();
        if (bill.Status == "Paid") return BadRequest(new { message = "Bill is already paid" });

        var product = await _db.Products.FindAsync(req.ProductId);
        if (product == null) return NotFound(new { message = "Product not found" });

        var item = new GirlBillItem
        {
            GirlBillId = id,
            ProductId = product.Id,
            ProductName = product.Name,
            Quantity = req.Quantity,
            UnitPrice = product.Price,
            DiscountPercent = req.DiscountPercent,
            HasServiceCharge = product.HasServiceCharge,
            ServiceChargePercent = product.ServiceChargePercent,
            Notes = req.Notes
        };
        _db.GirlBillItems.Add(item);
        await _db.SaveChangesAsync();

        var full = await LoadFull(id);
        return Ok(Map(full!));
    }

    // DELETE /api/girl-bills/{id}/items/{itemId}
    [HttpDelete("{id}/items/{itemId}")]
    public async Task<IActionResult> RemoveItem(int id, int itemId)
    {
        var bill = await _db.GirlBills.FindAsync(id);
        if (bill == null) return NotFound();
        if (bill.Status == "Paid") return BadRequest(new { message = "Bill is already paid" });

        var item = await _db.GirlBillItems.FirstOrDefaultAsync(i => i.Id == itemId && i.GirlBillId == id);
        if (item == null) return NotFound();

        _db.GirlBillItems.Remove(item);
        await _db.SaveChangesAsync();

        var full = await LoadFull(id);
        return Ok(Map(full!));
    }

    // POST /api/girl-bills/{id}/payments
    [HttpPost("{id}/payments")]
    public async Task<IActionResult> AddPayment(int id, [FromBody] AddGirlBillPaymentRequest req)
    {
        var bill = await LoadFull(id);
        if (bill == null) return NotFound();
        if (bill.Status == "Paid") return BadRequest(new { message = "Bill is already paid" });

        if (req.PaymentMethod == "Credit" && !req.CreditCustomerId.HasValue)
            return BadRequest(new { message = "Select a customer for credit payment" });

        var payment = new GirlBillPayment
        {
            GirlBillId = id,
            PaymentMethod = req.PaymentMethod,
            Amount = req.Amount,
            Reference = req.Reference
        };
        _db.GirlBillPayments.Add(payment);

        if (req.PaymentMethod == "Credit" && req.CreditCustomerId.HasValue)
        {
            var userId = int.Parse(User.FindFirst("sub")!.Value);
            _db.CustomerCreditTransactions.Add(new CustomerCreditTransaction
            {
                CustomerId = req.CreditCustomerId.Value,
                Type = "Credit",
                Amount = req.Amount,
                Notes = $"Girl Bill {bill.BillNumber}",
                CreatedById = userId
            });
        }

        await _db.SaveChangesAsync();

        // Reload and check if fully paid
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

    // POST /api/girl-bills/{id}/add-package
    [HttpPost("{id}/add-package")]
    public async Task<IActionResult> AddPackage(int id, [FromBody] AddGirlBillPackageRequest req)
    {
        var bill = await LoadFull(id);
        if (bill == null) return NotFound();
        if (bill.Status == "Paid") return BadRequest(new { message = "Bill is already paid" });

        var pkg = await _db.Packages
            .Include(p => p.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(p => p.Id == req.PackageId);
        if (pkg == null) return NotFound(new { message = "Package not found" });

        // Header line — package name at package price, qty 1, no service charge
        _db.GirlBillItems.Add(new GirlBillItem
        {
            GirlBillId = id,
            IsPackageHeader = true,
            PackageId = pkg.Id,
            ProductName = pkg.Name,
            Quantity = 1,
            UnitPrice = pkg.Price,
            DiscountPercent = 0,
            HasServiceCharge = false
        });

        // Product lines — price Rs.0, required + chosen optional, no service charge
        var optionalIds = req.SelectedOptionalItemIds ?? new List<int>();
        foreach (var item in pkg.Items)
        {
            if (item.IsOptional && !optionalIds.Contains(item.Id)) continue;
            _db.GirlBillItems.Add(new GirlBillItem
            {
                GirlBillId = id,
                IsPackageHeader = false,
                PackageId = pkg.Id,
                ProductId = item.ProductId,
                ProductName = item.Product.Name,
                Quantity = item.Quantity,
                UnitPrice = 0,
                DiscountPercent = 0,
                HasServiceCharge = false
            });
        }

        await _db.SaveChangesAsync();
        return Ok(Map((await LoadFull(id))!));
    }
}
