using NCMS.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NCMS.Core.DTOs.StaffBills;
using NCMS.Core.Entities;
using NCMS.Infrastructure.Data;

namespace NCMS.API.Controllers;

[ApiController]
[Route("api/staff-bills")]
[Authorize]
public class StaffBillsController : ControllerBase
{
    private readonly AppDbContext _db;
    public StaffBillsController(AppDbContext db) => _db = db;

    private StaffBillDto Map(StaffBill b)
    {
        var items = b.Items.Select(i => new StaffBillItemDto
        {
            Id = i.Id, ProductId = i.ProductId, ProductName = i.ProductName,
            Quantity = i.Quantity, UnitPrice = i.UnitPrice, DiscountPercent = i.DiscountPercent,
            LineTotal = i.LineTotal, DiscountAmount = i.DiscountAmount, FinalAmount = i.FinalAmount,
            Notes = i.Notes
        }).ToList();
        var payments = b.Payments.Select(p => new StaffBillPaymentDto
        { Id = p.Id, PaymentMethod = p.PaymentMethod, Amount = p.Amount, Reference = p.Reference, PaidAt = p.PaidAt }).ToList();
        var subTotal = items.Sum(i => i.LineTotal);
        var totalDiscount = items.Sum(i => i.DiscountAmount);
        var total = items.Sum(i => i.FinalAmount);
        var paid = payments.Sum(p => p.Amount);
        return new StaffBillDto
        {
            Id = b.Id, BillNumber = b.BillNumber, StaffName = b.StaffName,
            Status = b.Status, CreatedAt = b.CreatedAt,
            Items = items, Payments = payments,
            SubTotal = subTotal, TotalDiscount = totalDiscount,
            Total = total, PaidAmount = paid, BalanceDue = Math.Max(0, total - paid)
        };
    }

    private async Task<StaffBill?> Load(int id) =>
        await _db.StaffBills.Include(b => b.Items).ThenInclude(i => i.Product)
            .Include(b => b.Payments).FirstOrDefaultAsync(b => b.Id == id);

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var bills = await _db.StaffBills.Include(b => b.Items).ThenInclude(i => i.Product)
            .Include(b => b.Payments).OrderByDescending(b => b.CreatedAt).ToListAsync();
        return Ok(bills.Select(Map));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var b = await Load(id);
        return b == null ? NotFound() : Ok(Map(b));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStaffBillRequest req)
    {
        if (!await _db.Sessions.AnyAsync(s => s.Status == "Open"))
            return BadRequest(new { message = "No active session. Please start a session first." });
        if (string.IsNullOrWhiteSpace(req.StaffName)) return BadRequest(new { message = "Staff name is required" });
        var count = await _db.StaffBills.CountAsync() + 1;
        var bill = new StaffBill
        {
            BillNumber = $"SB-{LkTime.Now:yyyyMMdd}-{count:D3}",
            StaffName = req.StaffName.Trim(),
            Status = "Open",
            CreatedAt = LkTime.Now
        };
        _db.StaffBills.Add(bill);
        await _db.SaveChangesAsync();
        var b = await Load(bill.Id);
        return Ok(Map(b!));
    }

    [HttpPost("{id}/items")]
    public async Task<IActionResult> AddItem(int id, [FromBody] AddStaffBillItemRequest req)
    {
        var bill = await Load(id);
        if (bill == null) return NotFound();
        if (bill.Status == "Paid") return BadRequest(new { message = "Bill is already paid" });
        var product = await _db.Products.FindAsync(req.ProductId);
        if (product == null) return BadRequest(new { message = "Product not found" });
        var item = new StaffBillItem
        {
            StaffBillId = id, ProductId = req.ProductId, ProductName = product.Name,
            Quantity = req.Quantity <= 0 ? 1 : req.Quantity,
            UnitPrice = product.Price,
            DiscountPercent = Math.Clamp(req.DiscountPercent, 0, 100),
            Notes = req.Notes
        };
        _db.StaffBillItems.Add(item);
        await _db.SaveChangesAsync();
        var b = await Load(id);
        return Ok(Map(b!));
    }

    [HttpDelete("{id}/items/{itemId}")]
    public async Task<IActionResult> RemoveItem(int id, int itemId)
    {
        var item = await _db.StaffBillItems.FirstOrDefaultAsync(i => i.Id == itemId && i.StaffBillId == id);
        if (item == null) return NotFound();
        _db.StaffBillItems.Remove(item);
        await _db.SaveChangesAsync();
        var b = await Load(id);
        return Ok(Map(b!));
    }

    [HttpPost("{id}/payments")]
    public async Task<IActionResult> AddPayment(int id, [FromBody] AddStaffBillPaymentRequest req)
    {
        var b = await Load(id);
        if (b == null) return NotFound();
        var dto = Map(b);
        if (dto.BalanceDue <= 0) return BadRequest(new { message = "No balance due" });
        if (req.Amount <= 0) return BadRequest(new { message = "Amount must be positive" });
        if (req.PaymentMethod == "Credit" && !req.CreditCustomerId.HasValue)
            return BadRequest(new { message = "Select a customer for credit payment" });

        var payment = new StaffBillPayment
        {
            StaffBillId = id, PaymentMethod = req.PaymentMethod,
            Amount = req.Amount, Reference = req.Reference, PaidAt = LkTime.Now
        };
        _db.StaffBillPayments.Add(payment);

        if (req.PaymentMethod == "Credit" && req.CreditCustomerId.HasValue)
        {
            var userId = int.Parse(User.FindFirst("sub")!.Value);
            _db.CustomerCreditTransactions.Add(new CustomerCreditTransaction
            {
                CustomerId = req.CreditCustomerId.Value,
                Type = "Credit",
                Amount = req.Amount,
                Notes = $"Staff Bill {b.BillNumber}",
                CreatedById = userId
            });
        }
        // Check if fully paid
        var totalPaid = b.Payments.Sum(p => p.Amount) + req.Amount;
        var total = b.Items.Sum(i => i.FinalAmount);
        if (totalPaid >= total)
        {
            b.Status = "Paid";

            // Deduct stock for all items when bill is paid
            foreach (var item in b.Items)
            {
                var stock = await _db.StockLevels.FirstOrDefaultAsync(s => s.ProductId == item.ProductId);
                if (stock != null)
                {
                    stock.CurrentStock -= item.Quantity;
                    stock.LastUpdated = LkTime.Now;
                }
            }
        }
        await _db.SaveChangesAsync();
        var updated = await Load(id);
        return Ok(Map(updated!));
    }
}
