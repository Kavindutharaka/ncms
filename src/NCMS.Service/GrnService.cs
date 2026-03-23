using NCMS.Core;
using Microsoft.EntityFrameworkCore;
using NCMS.Core.DTOs.Grn;
using NCMS.Core.Entities;
using NCMS.Infrastructure.Data;

namespace NCMS.Service;

public class GrnService
{
    private readonly AppDbContext _context;
    public GrnService(AppDbContext context) => _context = context;

    public async Task<List<GrnDto>> GetGrnsAsync(DateTime? from = null, DateTime? to = null)
    {
        var query = _context.GoodsReceivedNotes
            .Include(g => g.Supplier).Include(g => g.ReceivedBy).Include(g => g.Items).ThenInclude(i => i.Product)
            .AsQueryable();
        if (from.HasValue) query = query.Where(g => g.ReceivedDate >= from.Value);
        if (to.HasValue) query = query.Where(g => g.ReceivedDate <= to.Value);
        return await query.OrderByDescending(g => g.ReceivedDate)
            .Select(g => MapGrn(g)).ToListAsync();
    }

    public async Task<GrnDto?> GetGrnAsync(int id)
    {
        var grn = await _context.GoodsReceivedNotes
            .Include(g => g.Supplier).Include(g => g.ReceivedBy).Include(g => g.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(g => g.Id == id);
        return grn == null ? null : MapGrn(grn);
    }

    public async Task<GrnDto> CreateGrnAsync(CreateGrnRequest req, int userId)
    {
        var count = await _context.GoodsReceivedNotes.CountAsync() + 1;
        var grn = new GoodsReceivedNote
        {
            GrnNumber = $"GRN-{LkTime.Now:yyyyMMdd}-{count:D3}",
            SupplierId = req.SupplierId, ReceivedDate = req.ReceivedDate,
            ReceivedById = userId, Notes = req.Notes
        };

        decimal totalCost = 0;
        foreach (var item in req.Items)
        {
            var lineTotal = item.Quantity * item.UnitCost;
            totalCost += lineTotal;
            grn.Items.Add(new GrnItem
            {
                ProductId = item.ProductId, Quantity = item.Quantity,
                UnitCost = item.UnitCost, TotalCost = lineTotal
            });
        }
        grn.TotalCost = totalCost;
        _context.GoodsReceivedNotes.Add(grn);
        await _context.SaveChangesAsync();

        // Update stock levels
        foreach (var item in req.Items)
        {
            var stock = await _context.StockLevels.FirstOrDefaultAsync(s => s.ProductId == item.ProductId);
            if (stock != null)
            {
                stock.CurrentStock += item.Quantity;
                stock.LastUpdated = LkTime.Now;
            }
            else
            {
                _context.StockLevels.Add(new StockLevel
                {
                    ProductId = item.ProductId, CurrentStock = item.Quantity
                });
            }
        }
        await _context.SaveChangesAsync();
        return (await GetGrnAsync(grn.Id))!;
    }

    private static GrnDto MapGrn(GoodsReceivedNote g) => new()
    {
        Id = g.Id, GrnNumber = g.GrnNumber, SupplierName = g.Supplier.Name,
        ReceivedDate = g.ReceivedDate, ReceivedByName = g.ReceivedBy.FullName,
        TotalCost = g.TotalCost, Notes = g.Notes,
        Items = g.Items.Select(i => new GrnItemDto
        {
            ProductId = i.ProductId, ProductName = i.Product.Name,
            Quantity = i.Quantity, UnitCost = i.UnitCost, TotalCost = i.TotalCost
        }).ToList()
    };
}
