using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NCMS.Core.Entities;
using NCMS.Infrastructure.Data;

namespace NCMS.API.Controllers;

[ApiController]
[Route("api/packages")]
[Authorize]
public class PackagesController : ControllerBase
{
    private readonly AppDbContext _db;
    public PackagesController(AppDbContext db) => _db = db;

    private static object MapPackage(Package p) => new
    {
        p.Id,
        p.Name,
        p.Price,
        p.IsActive,
        p.CreatedAt,
        Items = p.Items.Select(i => new
        {
            i.Id,
            i.ProductId,
            productName = i.Product.Name,
            productPrice = i.Product.Price,
            i.Quantity,
            i.IsOptional,
            i.SelectionGroup
        }).ToList()
    };

    // GET /api/packages
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool activeOnly = false)
    {
        var query = _db.Packages
            .Include(p => p.Items).ThenInclude(i => i.Product)
            .AsQueryable();
        if (activeOnly) query = query.Where(p => p.IsActive);
        var packages = await query.OrderBy(p => p.Name).ToListAsync();
        return Ok(packages.Select(MapPackage));
    }

    // GET /api/packages/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var pkg = await _db.Packages
            .Include(p => p.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(p => p.Id == id);
        return pkg == null ? NotFound() : Ok(MapPackage(pkg));
    }

    // POST /api/packages
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePackageRequest req)
    {
        var pkg = new Package { Name = req.Name, Price = req.Price };
        _db.Packages.Add(pkg);
        await _db.SaveChangesAsync();
        var full = await _db.Packages
            .Include(p => p.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(p => p.Id == pkg.Id);
        return Ok(MapPackage(full!));
    }

    // PUT /api/packages/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePackageRequest req)
    {
        var pkg = await _db.Packages.FindAsync(id);
        if (pkg == null) return NotFound();
        pkg.Name = req.Name;
        pkg.Price = req.Price;
        pkg.IsActive = req.IsActive;
        await _db.SaveChangesAsync();
        var full = await _db.Packages
            .Include(p => p.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(p => p.Id == id);
        return Ok(MapPackage(full!));
    }

    // POST /api/packages/{id}/items
    [HttpPost("{id}/items")]
    public async Task<IActionResult> AddItem(int id, [FromBody] AddPackageItemRequest req)
    {
        var pkg = await _db.Packages.FindAsync(id);
        if (pkg == null) return NotFound();

        var product = await _db.Products.FindAsync(req.ProductId);
        if (product == null) return NotFound(new { message = "Product not found" });

        _db.PackageItems.Add(new PackageItem
        {
            PackageId = id,
            ProductId = req.ProductId,
            Quantity = req.Quantity,
            IsOptional = req.IsOptional,
            SelectionGroup = string.IsNullOrWhiteSpace(req.SelectionGroup) ? null : req.SelectionGroup.Trim()
        });
        await _db.SaveChangesAsync();

        var full = await _db.Packages
            .Include(p => p.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(p => p.Id == id);
        return Ok(MapPackage(full!));
    }

    // DELETE /api/packages/{id}/items/{itemId}
    [HttpDelete("{id}/items/{itemId}")]
    public async Task<IActionResult> RemoveItem(int id, int itemId)
    {
        var item = await _db.PackageItems.FirstOrDefaultAsync(i => i.Id == itemId && i.PackageId == id);
        if (item == null) return NotFound();
        _db.PackageItems.Remove(item);
        await _db.SaveChangesAsync();
        var full = await _db.Packages
            .Include(p => p.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(p => p.Id == id);
        return Ok(MapPackage(full!));
    }
}

public class CreatePackageRequest
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

public class UpdatePackageRequest
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;
}

public class AddPackageItemRequest
{
    public int ProductId { get; set; }
    public decimal Quantity { get; set; } = 1;
    public bool IsOptional { get; set; } = false;
    public string? SelectionGroup { get; set; }
}
