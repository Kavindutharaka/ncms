using NCMS.Core;
using Microsoft.EntityFrameworkCore;
using NCMS.Core.DTOs.Tables;
using NCMS.Infrastructure.Data;

namespace NCMS.Service;

public class KotService
{
    private readonly AppDbContext _context;
    public KotService(AppDbContext context) => _context = context;

    public async Task<List<KotDto>> GetPendingKotsAsync()
    {
        return await _context.KotTickets
            .Include(k => k.Order).ThenInclude(o => o.Table)
            .Include(k => k.Items).ThenInclude(i => i.OrderItem).ThenInclude(oi => oi.Product)
            .Where(k => k.Status != "Ready")
            .OrderBy(k => k.CreatedAt)
            .Select(k => new KotDto
            {
                Id = k.Id, KotNumber = k.KotNumber, OrderId = k.OrderId,
                OrderNumber = k.Order.OrderNumber, TableNumber = k.Order.Table.TableNumber,
                Status = k.Status, CreatedAt = k.CreatedAt,
                MinutesElapsed = (int)(LkTime.Now - k.CreatedAt).TotalMinutes,
                Items = k.Items.Select(i => new KotItemDto
                {
                    Id = i.Id, ProductName = i.OrderItem.Product.Name,
                    Quantity = i.Quantity, Notes = i.OrderItem.Notes
                }).ToList()
            }).ToListAsync();
    }

    public async Task<bool> UpdateKotStatusAsync(int kotId, string status)
    {
        var kot = await _context.KotTickets.Include(k => k.Items).FirstOrDefaultAsync(k => k.Id == kotId);
        if (kot == null) return false;
        kot.Status = status;
        if (status == "Preparing") kot.PreparedAt = LkTime.Now;
        if (status == "Ready")
        {
            kot.ReadyAt = LkTime.Now;
            // Update order items
            var itemIds = kot.Items.Select(i => i.OrderItemId).ToList();
            var orderItems = await _context.OrderItems.Where(oi => itemIds.Contains(oi.Id)).ToListAsync();
            foreach (var oi in orderItems) oi.KotStatus = "Ready";
        }
        await _context.SaveChangesAsync();
        return true;
    }
}
