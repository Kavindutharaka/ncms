using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NCMS.Core.DTOs.Orders;
using NCMS.Infrastructure.Data;
using NCMS.Service;

namespace NCMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly OrderService _service;
    private readonly AppDbContext _db;
    public OrdersController(OrderService service, AppDbContext db) { _service = service; _db = db; }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? status, [FromQuery] int? tableId)
        => Ok(await _service.GetOrdersAsync(status, tableId));

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await _service.GetOrderAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest req)
    {
        if (!await _db.Sessions.AnyAsync(s => s.Status == "Open"))
            return BadRequest(new { message = "No active session. Please start a session first." });
        return Ok(await _service.CreateOrderAsync(req));
    }

    [HttpPost("{id}/items")]
    public async Task<IActionResult> AddItem(int id, [FromBody] AddOrderItemRequest req)
    {
        var result = await _service.AddItemAsync(id, req);
        return result == null ? BadRequest(new { message = "Cannot add item" }) : Ok(result);
    }

    [HttpDelete("{id}/items/{itemId}")]
    public async Task<IActionResult> RemoveItem(int id, int itemId)
        => await _service.RemoveItemAsync(id, itemId) ? Ok() : BadRequest(new { message = "Cannot remove item" });

    [HttpDelete("{id}/remove-package/{packageId}")]
    public async Task<IActionResult> RemovePackage(int id, int packageId)
    {
        var (success, error) = await _service.RemovePackageAsync(id, packageId);
        return success ? Ok(await _service.GetOrderAsync(id)) : BadRequest(new { message = error });
    }

    [HttpPost("{id}/send-to-kitchen")]
    public async Task<IActionResult> SendToKitchen(int id)
    {
        var result = await _service.SendToKitchenAsync(id);
        return result == null ? BadRequest(new { message = "No pending items" }) : Ok(result);
    }

    // POST /api/orders/{id}/add-package
    [HttpPost("{id}/add-package")]
    public async Task<IActionResult> AddPackage(int id, [FromBody] AddOrderPackageRequest req)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order == null) return NotFound();
        if (order.Status != "Open") return BadRequest(new { message = "Order is not open" });

        var pkg = await _db.Packages
            .Include(p => p.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(p => p.Id == req.PackageId);
        if (pkg == null) return NotFound(new { message = "Package not found" });

        // Header line — package name + price, won't go to kitchen
        _db.OrderItems.Add(new NCMS.Core.Entities.OrderItem
        {
            OrderId = id,
            IsPackageHeader = true,
            PackageId = pkg.Id,
            ProductName = pkg.Name,
            Quantity = 1,
            UnitPrice = pkg.Price,
            HasServiceCharge = false,
            ServiceChargePercent = 0,
            KotStatus = "N/A"
        });

        // Product lines — price Rs.0, go to kitchen
        var optionalIds = req.SelectedOptionalItemIds ?? new List<int>();
        foreach (var item in pkg.Items)
        {
            if (item.IsOptional && !optionalIds.Contains(item.Id)) continue;

            _db.OrderItems.Add(new NCMS.Core.Entities.OrderItem
            {
                OrderId = id,
                IsPackageHeader = false,
                PackageId = pkg.Id,
                ProductId = item.ProductId,
                ProductName = item.Product.Name,
                Quantity = item.Quantity,
                UnitPrice = 0,
                HasServiceCharge = false,
                ServiceChargePercent = 0,
                KotStatus = "Pending",
                Notes = pkg.Name
            });
        }

        await _db.SaveChangesAsync();
        var result = await _service.GetOrderAsync(id);
        return Ok(result);
    }
}

public class AddOrderPackageRequest
{
    public int PackageId { get; set; }
    public List<int>? SelectedOptionalItemIds { get; set; }
}
