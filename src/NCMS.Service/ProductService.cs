using Microsoft.EntityFrameworkCore;
using NCMS.Core.DTOs.Products;
using NCMS.Core.Entities;
using NCMS.Infrastructure.Data;

namespace NCMS.Service;

public class ProductService
{
    private readonly AppDbContext _context;
    public ProductService(AppDbContext context) => _context = context;

    // Categories
    public async Task<List<CategoryDto>> GetCategoriesAsync(bool activeOnly = false)
    {
        var query = _context.ProductCategories.AsQueryable();
        if (activeOnly) query = query.Where(c => c.IsActive);
        return await query.OrderBy(c => c.SortOrder)
            .Select(c => new CategoryDto
            {
                Id = c.Id, Name = c.Name, Description = c.Description,
                SortOrder = c.SortOrder, IsActive = c.IsActive,
                ProductCount = c.Products.Count(p => p.IsActive)
            }).ToListAsync();
    }

    public async Task<CategoryDto?> GetCategoryAsync(int id)
    {
        return await _context.ProductCategories.Where(c => c.Id == id)
            .Select(c => new CategoryDto
            {
                Id = c.Id, Name = c.Name, Description = c.Description,
                SortOrder = c.SortOrder, IsActive = c.IsActive,
                ProductCount = c.Products.Count(p => p.IsActive)
            }).FirstOrDefaultAsync();
    }

    public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryRequest req)
    {
        var entity = new ProductCategory { Name = req.Name, Description = req.Description, SortOrder = req.SortOrder };
        _context.ProductCategories.Add(entity);
        await _context.SaveChangesAsync();
        return (await GetCategoryAsync(entity.Id))!;
    }

    public async Task<CategoryDto?> UpdateCategoryAsync(int id, CreateCategoryRequest req)
    {
        var entity = await _context.ProductCategories.FindAsync(id);
        if (entity == null) return null;
        entity.Name = req.Name;
        entity.Description = req.Description;
        entity.SortOrder = req.SortOrder;
        await _context.SaveChangesAsync();
        return await GetCategoryAsync(id);
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        var entity = await _context.ProductCategories.FindAsync(id);
        if (entity == null) return false;
        entity.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }

    // Products
    public async Task<List<ProductDto>> GetProductsAsync(int? categoryId = null, string? search = null, bool activeOnly = false)
    {
        var query = _context.Products.Include(p => p.Category).AsQueryable();
        if (activeOnly) query = query.Where(p => p.IsActive);
        if (categoryId.HasValue) query = query.Where(p => p.CategoryId == categoryId.Value);
        if (!string.IsNullOrEmpty(search)) query = query.Where(p => p.Name.Contains(search));
        return await query.OrderBy(p => p.Name)
            .Select(p => new ProductDto
            {
                Id = p.Id, Name = p.Name, CategoryId = p.CategoryId,
                CategoryName = p.Category.Name, Price = p.Price, CostPrice = p.CostPrice,
                HasServiceCharge = p.HasServiceCharge,
                ServiceChargePercent = p.ServiceChargePercent,
                IsActive = p.IsActive, ImageUrl = p.ImageUrl, Location = p.Location
            }).ToListAsync();
    }

    public async Task<ProductDto?> GetProductAsync(int id)
    {
        return await _context.Products.Include(p => p.Category).Where(p => p.Id == id)
            .Select(p => new ProductDto
            {
                Id = p.Id, Name = p.Name, CategoryId = p.CategoryId,
                CategoryName = p.Category.Name, Price = p.Price, CostPrice = p.CostPrice,
                HasServiceCharge = p.HasServiceCharge,
                ServiceChargePercent = p.ServiceChargePercent,
                IsActive = p.IsActive, ImageUrl = p.ImageUrl, Location = p.Location
            }).FirstOrDefaultAsync();
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductRequest req)
    {
        var entity = new Product
        {
            Name = req.Name, CategoryId = req.CategoryId, Price = req.Price, CostPrice = req.CostPrice,
            HasServiceCharge = req.HasServiceCharge,
            ServiceChargePercent = req.ServiceChargePercent, ImageUrl = req.ImageUrl,
            Location = req.Location
        };
        _context.Products.Add(entity);
        await _context.SaveChangesAsync();
        // Auto-create stock level
        _context.StockLevels.Add(new StockLevel { ProductId = entity.Id });
        await _context.SaveChangesAsync();
        return (await GetProductAsync(entity.Id))!;
    }

    public async Task<ProductDto?> UpdateProductAsync(int id, CreateProductRequest req)
    {
        var entity = await _context.Products.FindAsync(id);
        if (entity == null) return null;
        entity.Name = req.Name; entity.CategoryId = req.CategoryId;
        entity.Price = req.Price; entity.CostPrice = req.CostPrice; entity.HasServiceCharge = req.HasServiceCharge;
        entity.ServiceChargePercent = req.ServiceChargePercent; entity.ImageUrl = req.ImageUrl;
        entity.Location = req.Location;
        await _context.SaveChangesAsync();
        return await GetProductAsync(id);
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var entity = await _context.Products.FindAsync(id);
        if (entity == null) return false;
        entity.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }
}
