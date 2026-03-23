using NCMS.Core;
using Microsoft.EntityFrameworkCore;
using NCMS.Core.DTOs.Orders;
using NCMS.Core.Entities;
using NCMS.Infrastructure.Data;

namespace NCMS.Service;

public class OrderService
{
    private readonly AppDbContext _context;
    public OrderService(AppDbContext context) => _context = context;

    public async Task<List<OrderDto>> GetOrdersAsync(string? status = null, int? tableId = null)
    {
        var query = _context.Orders
            .Include(o => o.Table).Include(o => o.Waiter).Include(o => o.Items).ThenInclude(i => i.Product)
            .AsQueryable();
        if (!string.IsNullOrEmpty(status)) query = query.Where(o => o.Status == status);
        if (tableId.HasValue) query = query.Where(o => o.TableId == tableId.Value);
        return await query.OrderByDescending(o => o.CreatedAt).Select(o => MapOrder(o)).ToListAsync();
    }

    public async Task<OrderDto?> GetOrderAsync(int id)
    {
        var order = await _context.Orders
            .Include(o => o.Table).Include(o => o.Waiter).Include(o => o.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
        return order == null ? null : MapOrder(order);
    }

    public async Task<OrderDto> CreateOrderAsync(CreateOrderRequest req)
    {
        var count = await _context.Orders.CountAsync(o => o.CreatedAt.Date == LkTime.Now.Date) + 1;
        var order = new Order
        {
            OrderNumber = $"ORD-{LkTime.Now:yyyyMMdd}-{count:D3}",
            TableId = req.TableId,
            WaiterId = req.WaiterId,
            Status = "Open"
        };
        _context.Orders.Add(order);

        var table = await _context.RestaurantTables.FindAsync(req.TableId);
        if (table != null) table.Status = "Occupied";

        await _context.SaveChangesAsync();
        return (await GetOrderAsync(order.Id))!;
    }

    public async Task<OrderDto?> AddItemAsync(int orderId, AddOrderItemRequest req)
    {
        var order = await _context.Orders.Include(o => o.Table).Include(o => o.Waiter)
            .FirstOrDefaultAsync(o => o.Id == orderId);
        if (order == null || order.Status != "Open") return null;

        var product = await _context.Products.FindAsync(req.ProductId);
        if (product == null) return null;

        var existing = await _context.OrderItems
            .FirstOrDefaultAsync(i => i.OrderId == orderId && i.ProductId == req.ProductId && i.KotStatus == "Pending" && i.PackageId == null && !i.IsPackageHeader);

        if (existing != null)
        {
            existing.Quantity += req.Quantity;
            if (!string.IsNullOrEmpty(req.Notes)) existing.Notes = req.Notes;
        }
        else
        {
            _context.OrderItems.Add(new OrderItem
            {
                OrderId = orderId, ProductId = req.ProductId,
                ProductName = product.Name,
                Quantity = req.Quantity,
                UnitPrice = product.Price, HasServiceCharge = product.HasServiceCharge,
                ServiceChargePercent = product.ServiceChargePercent,
                KotStatus = "Pending", Notes = req.Notes
            });
        }

        // Write table item log
        _context.TableItemLogs.Add(new TableItemLog
        {
            TableNumber = order.Table?.TableNumber ?? "",
            ProductName = product.Name,
            Quantity = req.Quantity,
            WaiterName = order.Waiter?.FullName ?? "",
            OrderId = orderId
        });

        order.UpdatedAt = LkTime.Now;
        await _context.SaveChangesAsync();
        return await GetOrderAsync(orderId);
    }

    public async Task<bool> RemoveItemAsync(int orderId, int itemId)
    {
        var item = await _context.OrderItems.FirstOrDefaultAsync(i => i.Id == itemId && i.OrderId == orderId);
        if (item == null || item.KotStatus != "Pending") return false;
        _context.OrderItems.Remove(item);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<(bool success, string error)> RemovePackageAsync(int orderId, int packageId)
    {
        var items = await _context.OrderItems
            .Where(i => i.OrderId == orderId && i.PackageId == packageId)
            .ToListAsync();
        if (!items.Any()) return (false, "Package not found in order");

        var sent = items.Any(i => !i.IsPackageHeader && i.KotStatus != "Pending");
        if (sent) return (false, "Cannot remove — some items already sent to kitchen");

        _context.OrderItems.RemoveRange(items);
        await _context.SaveChangesAsync();
        return (true, "");
    }

    public async Task<OrderDto?> SendToKitchenAsync(int orderId)
    {
        var pendingItems = await _context.OrderItems
            .Where(i => i.OrderId == orderId && i.KotStatus == "Pending")
            .ToListAsync();
        if (!pendingItems.Any()) return null;

        var count = await _context.KotTickets.CountAsync() + 1;
        var kot = new KotTicket
        {
            KotNumber = $"KOT-{LkTime.Now:yyyyMMdd}-{count:D3}",
            OrderId = orderId, Status = "Pending"
        };
        _context.KotTickets.Add(kot);
        await _context.SaveChangesAsync();

        foreach (var item in pendingItems)
        {
            _context.KotItems.Add(new KotItem { KotId = kot.Id, OrderItemId = item.Id, Quantity = item.Quantity });
            item.KotStatus = "Preparing";
        }
        await _context.SaveChangesAsync();
        return await GetOrderAsync(orderId);
    }

    private static OrderDto MapOrder(Order o) => new()
    {
        Id = o.Id, OrderNumber = o.OrderNumber, TableId = o.TableId,
        TableNumber = o.Table.TableNumber, WaiterId = o.WaiterId,
        WaiterName = o.Waiter.FullName, Status = o.Status, CreatedAt = o.CreatedAt,
        Items = o.Items.Select(i => new OrderItemDto
        {
            Id = i.Id, ProductId = i.ProductId,
            IsPackageHeader = i.IsPackageHeader, PackageId = i.PackageId,
            ProductName = !string.IsNullOrEmpty(i.ProductName) ? i.ProductName : (i.Product?.Name ?? ""),
            Quantity = i.Quantity, UnitPrice = i.UnitPrice,
            HasServiceCharge = i.HasServiceCharge, ServiceChargePercent = i.ServiceChargePercent,
            KotStatus = i.KotStatus, Notes = i.Notes
        }).ToList(),
        Total = o.Items.Sum(i => i.Quantity * i.UnitPrice)
    };
}
