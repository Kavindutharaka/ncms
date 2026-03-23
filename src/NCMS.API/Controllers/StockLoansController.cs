using NCMS.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NCMS.Core.Entities;
using NCMS.Infrastructure.Data;

namespace NCMS.API.Controllers;

[ApiController]
[Route("api/stock-loans")]
[Authorize]
public class StockLoansController : ControllerBase
{
    private readonly AppDbContext _db;
    public StockLoansController(AppDbContext db) { _db = db; }

    private object Map(StockLoan l) => new
    {
        l.Id,
        l.ProductId,
        l.ProductName,
        l.Quantity,
        l.PersonName,
        l.Notes,
        l.Status,
        l.OutAt,
        l.ReturnedAt
    };

    // GET /api/stock-loans
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var loans = await _db.StockLoans
            .OrderByDescending(l => l.OutAt)
            .ToListAsync();
        return Ok(loans.Select(Map));
    }

    // POST /api/stock-loans  — OUT
    [HttpPost]
    public async Task<IActionResult> Out([FromBody] CreateStockLoanRequest req)
    {
        var product = await _db.Products.FindAsync(req.ProductId);
        if (product == null) return NotFound(new { message = "Product not found" });

        var stock = await _db.StockLevels.FirstOrDefaultAsync(s => s.ProductId == req.ProductId);
        if (stock != null)
        {
            stock.CurrentStock -= req.Quantity;
            stock.LastUpdated = LkTime.Now;
        }

        var loan = new StockLoan
        {
            ProductId = req.ProductId,
            ProductName = product.Name,
            Quantity = req.Quantity,
            PersonName = req.PersonName,
            Notes = req.Notes,
            Status = "Out"
        };
        _db.StockLoans.Add(loan);
        await _db.SaveChangesAsync();
        return Ok(Map(loan));
    }

    // PUT /api/stock-loans/{id}/return  — IN (returned)
    [HttpPut("{id}/return")]
    public async Task<IActionResult> Return(int id)
    {
        var loan = await _db.StockLoans.FindAsync(id);
        if (loan == null) return NotFound();
        if (loan.Status == "Returned") return BadRequest(new { message = "Already returned" });

        loan.Status = "Returned";
        loan.ReturnedAt = LkTime.Now;

        var stock = await _db.StockLevels.FirstOrDefaultAsync(s => s.ProductId == loan.ProductId);
        if (stock != null)
        {
            stock.CurrentStock += loan.Quantity;
            stock.LastUpdated = LkTime.Now;
        }

        await _db.SaveChangesAsync();
        return Ok(Map(loan));
    }
}

public class CreateStockLoanRequest
{
    public int ProductId { get; set; }
    public decimal Quantity { get; set; }
    public string PersonName { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
