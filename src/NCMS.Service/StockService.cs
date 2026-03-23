using Microsoft.EntityFrameworkCore;
using NCMS.Core.DTOs.Stock;
using NCMS.Infrastructure.Data;

namespace NCMS.Service;

public class StockService
{
    private readonly AppDbContext _context;
    public StockService(AppDbContext context) => _context = context;

    public async Task<List<StockLevelDto>> GetStockLevelsAsync()
    {
        return await _context.StockLevels
            .Include(s => s.Product).ThenInclude(p => p.Category)
            .Where(s => s.Product.IsActive)
            .OrderBy(s => s.Product.Name)
            .Select(s => new StockLevelDto
            {
                ProductId = s.ProductId, ProductName = s.Product.Name,
                CategoryName = s.Product.Category.Name,
                CurrentStock = s.CurrentStock, MinimumStock = s.MinimumStock,
                IsLowStock = s.CurrentStock < s.MinimumStock,
                LastUpdated = s.LastUpdated
            }).ToListAsync();
    }

    public async Task<List<StockLevelDto>> GetLowStockAsync()
    {
        return await _context.StockLevels
            .Include(s => s.Product).ThenInclude(p => p.Category)
            .Where(s => s.CurrentStock < s.MinimumStock && s.Product.IsActive)
            .Select(s => new StockLevelDto
            {
                ProductId = s.ProductId, ProductName = s.Product.Name,
                CategoryName = s.Product.Category.Name,
                CurrentStock = s.CurrentStock, MinimumStock = s.MinimumStock,
                IsLowStock = true, LastUpdated = s.LastUpdated
            }).ToListAsync();
    }

    public async Task<bool> UpdateMinimumStockAsync(int productId, decimal minimum)
    {
        var stock = await _context.StockLevels.FirstOrDefaultAsync(s => s.ProductId == productId);
        if (stock == null) return false;
        stock.MinimumStock = minimum;
        await _context.SaveChangesAsync();
        return true;
    }
}
