using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NCMS.Core.DTOs.Girls;
using NCMS.Core.Entities;
using NCMS.Infrastructure.Data;

namespace NCMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GirlsController : ControllerBase
{
    private readonly AppDbContext _db;
    public GirlsController(AppDbContext db) { _db = db; }

    // GET /api/girls
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var girls = await _db.Girls.ToListAsync();
        var girlIds = girls.Select(g => g.Id).ToList();

        // Load commission payments
        var commPayments = await _db.GirlCommissionPayments
            .Where(p => girlIds.Contains(p.GirlId))
            .ToListAsync();

        // Load SC item totals from girl bill items
        var girlBillGirls = await _db.GirlBillGirls
            .Where(gbg => girlIds.Contains(gbg.GirlId))
            .Include(gbg => gbg.GirlBill).ThenInclude(b => b.Items)
            .ToListAsync();

        var result = girls.Select(g =>
        {
            var bills = girlBillGirls.Where(gbg => gbg.GirlId == g.Id).Select(gbg => gbg.GirlBill).ToList();
            var scTotal = bills.SelectMany(b => b.Items).Where(i => i.HasServiceCharge).Sum(i => i.FinalAmount);
            var earned = scTotal * g.CommissionPercent / 100m;
            var paid = commPayments.Where(p => p.GirlId == g.Id).Sum(p => p.Amount);
            return new GirlDto
            {
                Id = g.Id,
                Name = g.Name,
                ContactNumber = g.ContactNumber,
                CommissionPercent = g.CommissionPercent,
                IsActive = g.IsActive,
                CreatedAt = g.CreatedAt,
                TotalCommissionEarned = earned,
                TotalCommissionPaid = paid,
                CommissionBalance = earned - paid
            };
        }).ToList();

        return Ok(result);
    }

    // GET /api/girls/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var g = await _db.Girls.FindAsync(id);
        if (g == null) return NotFound();

        var commPayments = await _db.GirlCommissionPayments.Where(p => p.GirlId == id).ToListAsync();
        var girlBillGirls = await _db.GirlBillGirls
            .Where(gbg => gbg.GirlId == id)
            .Include(gbg => gbg.GirlBill).ThenInclude(b => b.Items)
            .ToListAsync();

        var bills = girlBillGirls.Select(gbg => gbg.GirlBill).ToList();
        var scTotal = bills.SelectMany(b => b.Items).Where(i => i.HasServiceCharge).Sum(i => i.FinalAmount);
        var earned = scTotal * g.CommissionPercent / 100m;
        var paid = commPayments.Sum(p => p.Amount);

        return Ok(new GirlDto
        {
            Id = g.Id,
            Name = g.Name,
            ContactNumber = g.ContactNumber,
            CommissionPercent = g.CommissionPercent,
            IsActive = g.IsActive,
            CreatedAt = g.CreatedAt,
            TotalCommissionEarned = earned,
            TotalCommissionPaid = paid,
            CommissionBalance = earned - paid
        });
    }

    // POST /api/girls
    [HttpPost]
    [Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> Create([FromBody] CreateGirlRequest req)
    {
        var girl = new Girl
        {
            Name = req.Name.Trim(),
            ContactNumber = req.ContactNumber?.Trim(),
            CommissionPercent = req.CommissionPercent
        };
        _db.Girls.Add(girl);
        await _db.SaveChangesAsync();
        return Ok(new GirlDto { Id = girl.Id, Name = girl.Name, ContactNumber = girl.ContactNumber, CommissionPercent = girl.CommissionPercent, IsActive = girl.IsActive, CreatedAt = girl.CreatedAt });
    }

    // PUT /api/girls/{id}
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateGirlRequest req)
    {
        var girl = await _db.Girls.FindAsync(id);
        if (girl == null) return NotFound();
        girl.Name = req.Name.Trim();
        girl.ContactNumber = req.ContactNumber?.Trim();
        girl.CommissionPercent = req.CommissionPercent;
        girl.IsActive = req.IsActive;
        await _db.SaveChangesAsync();
        return Ok(new GirlDto { Id = girl.Id, Name = girl.Name, ContactNumber = girl.ContactNumber, CommissionPercent = girl.CommissionPercent, IsActive = girl.IsActive, CreatedAt = girl.CreatedAt });
    }

    // DELETE /api/girls/{id}
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var girl = await _db.Girls.FindAsync(id);
        if (girl == null) return NotFound();
        _db.Girls.Remove(girl);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Girl deleted successfully" });
    }

    // GET /api/girls/{id}/commission-payments
    [HttpGet("{id}/commission-payments")]
    public async Task<IActionResult> GetCommissionPayments(int id)
    {
        var girl = await _db.Girls.FindAsync(id);
        if (girl == null) return NotFound();
        var payments = await _db.GirlCommissionPayments
            .Where(p => p.GirlId == id)
            .OrderByDescending(p => p.PaidAt)
            .ToListAsync();
        return Ok(payments.Select(p => new GirlCommissionPaymentDto
        {
            Id = p.Id,
            GirlId = p.GirlId,
            GirlName = girl.Name,
            Amount = p.Amount,
            Notes = p.Notes,
            PaidAt = p.PaidAt
        }));
    }

    // POST /api/girls/commission-payments
    [HttpPost("commission-payments")]
    [Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> AddCommissionPayment([FromBody] AddGirlCommissionPaymentRequest req)
    {
        var girl = await _db.Girls.FindAsync(req.GirlId);
        if (girl == null) return NotFound(new { message = "Girl not found" });
        var payment = new GirlCommissionPayment
        {
            GirlId = req.GirlId,
            Amount = req.Amount,
            Notes = req.Notes
        };
        _db.GirlCommissionPayments.Add(payment);
        await _db.SaveChangesAsync();
        return Ok(new GirlCommissionPaymentDto
        {
            Id = payment.Id,
            GirlId = payment.GirlId,
            GirlName = girl.Name,
            Amount = payment.Amount,
            Notes = payment.Notes,
            PaidAt = payment.PaidAt
        });
    }
}
