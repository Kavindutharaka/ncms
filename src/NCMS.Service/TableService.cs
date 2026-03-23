using NCMS.Core;
using Microsoft.EntityFrameworkCore;
using NCMS.Core.DTOs.Tables;
using NCMS.Core.Entities;
using NCMS.Infrastructure.Data;

namespace NCMS.Service;

public class TableService
{
    private readonly AppDbContext _context;
    public TableService(AppDbContext context) => _context = context;

    public async Task<List<TableDto>> GetTablesAsync()
    {
        return await _context.RestaurantTables.Where(t => t.IsActive)
            .Select(t => new TableDto
            {
                Id = t.Id, TableNumber = t.TableNumber, Capacity = t.Capacity,
                LocationX = t.LocationX, LocationY = t.LocationY,
                Status = t.Status, IsActive = t.IsActive,
                CurrentWaiter = t.Orders.Where(o => o.Status == "Open" || o.Status == "Billed").Select(o => o.Waiter.FullName).FirstOrDefault(),
                CurrentOrderId = t.Orders.Where(o => o.Status == "Open" || o.Status == "Billed").Select(o => (int?)o.Id).FirstOrDefault(),
                CurrentOrderStatus = t.Orders.Where(o => o.Status == "Open" || o.Status == "Billed").Select(o => o.Status).FirstOrDefault()
            }).ToListAsync();
    }

    public async Task<TableDto?> GetTableAsync(int id)
    {
        return await _context.RestaurantTables.Where(t => t.Id == id)
            .Select(t => new TableDto
            {
                Id = t.Id, TableNumber = t.TableNumber, Capacity = t.Capacity,
                LocationX = t.LocationX, LocationY = t.LocationY,
                Status = t.Status, IsActive = t.IsActive,
                CurrentWaiter = t.Orders.Where(o => o.Status == "Open" || o.Status == "Billed").Select(o => o.Waiter.FullName).FirstOrDefault(),
                CurrentOrderId = t.Orders.Where(o => o.Status == "Open" || o.Status == "Billed").Select(o => (int?)o.Id).FirstOrDefault(),
                CurrentOrderStatus = t.Orders.Where(o => o.Status == "Open" || o.Status == "Billed").Select(o => o.Status).FirstOrDefault()
            }).FirstOrDefaultAsync();
    }

    public async Task<TableDto> CreateTableAsync(CreateTableRequest req)
    {
        var entity = new RestaurantTable
        {
            TableNumber = req.TableNumber, Capacity = req.Capacity,
            LocationX = req.LocationX, LocationY = req.LocationY
        };
        _context.RestaurantTables.Add(entity);
        await _context.SaveChangesAsync();
        return (await GetTableAsync(entity.Id))!;
    }

    public async Task<TableDto?> UpdateTableAsync(int id, CreateTableRequest req)
    {
        var entity = await _context.RestaurantTables.FindAsync(id);
        if (entity == null) return null;
        entity.TableNumber = req.TableNumber; entity.Capacity = req.Capacity;
        entity.LocationX = req.LocationX; entity.LocationY = req.LocationY;
        await _context.SaveChangesAsync();
        return await GetTableAsync(id);
    }

    public async Task<bool> UpdateStatusAsync(int id, string status)
    {
        var entity = await _context.RestaurantTables.FindAsync(id);
        if (entity == null) return false;
        entity.Status = status;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteTableAsync(int id)
    {
        var entity = await _context.RestaurantTables.FindAsync(id);
        if (entity == null) return false;
        entity.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }

    // Reservations
    public async Task<List<ReservationDto>> GetReservationsAsync(DateTime? date = null, string? status = null)
    {
        var query = _context.TableReservations.Include(r => r.Table).AsQueryable();
        if (date.HasValue) query = query.Where(r => r.ReservedFrom.Date == date.Value.Date);
        if (!string.IsNullOrEmpty(status)) query = query.Where(r => r.Status == status);
        return await query.OrderByDescending(r => r.ReservedFrom)
            .Select(r => new ReservationDto
            {
                Id = r.Id, TableId = r.TableId, TableNumber = r.Table.TableNumber,
                CustomerName = r.CustomerName, CustomerPhone = r.CustomerPhone,
                ReservedFrom = r.ReservedFrom, ReservedUntil = r.ReservedUntil,
                PartySize = r.PartySize, Status = r.Status, Notes = r.Notes
            }).ToListAsync();
    }

    public async Task<ReservationDto> CreateReservationAsync(CreateReservationRequest req)
    {
        var entity = new TableReservation
        {
            TableId = req.TableId, CustomerName = req.CustomerName,
            CustomerPhone = req.CustomerPhone, ReservedFrom = req.ReservedFrom,
            ReservedUntil = req.ReservedUntil, PartySize = req.PartySize, Notes = req.Notes
        };
        _context.TableReservations.Add(entity);

        var table = await _context.RestaurantTables.FindAsync(req.TableId);
        if (table != null) table.Status = "Reserved";

        await _context.SaveChangesAsync();
        return (await _context.TableReservations.Include(r => r.Table)
            .Where(r => r.Id == entity.Id)
            .Select(r => new ReservationDto
            {
                Id = r.Id, TableId = r.TableId, TableNumber = r.Table.TableNumber,
                CustomerName = r.CustomerName, CustomerPhone = r.CustomerPhone,
                ReservedFrom = r.ReservedFrom, ReservedUntil = r.ReservedUntil,
                PartySize = r.PartySize, Status = r.Status, Notes = r.Notes
            }).FirstOrDefaultAsync())!;
    }

    public async Task<bool> UpdateReservationStatusAsync(int id, string status)
    {
        var entity = await _context.TableReservations.FindAsync(id);
        if (entity == null) return false;
        entity.Status = status;

        if (status == "Cancelled" || status == "Completed")
        {
            var table = await _context.RestaurantTables.FindAsync(entity.TableId);
            if (table != null) table.Status = "Available";
        }
        await _context.SaveChangesAsync();
        return true;
    }

    // Dashboard
    public async Task<DashboardDto> GetDashboardAsync()
    {
        var today = LkTime.Now.Date;
        var todayBills = await _context.Bills.Where(b => b.CreatedAt.Date == today && b.Status != "Voided").ToListAsync();
        var tables = await _context.RestaurantTables.Where(t => t.IsActive).ToListAsync();
        var pendingKots = await _context.KotTickets.CountAsync(k => k.Status != "Ready");
        var recentOrders = await _context.Orders
            .Include(o => o.Table).Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt).Take(10)
            .Select(o => new RecentOrderDto
            {
                OrderNumber = o.OrderNumber, TableNumber = o.Table.TableNumber,
                Total = o.Items.Sum(i => i.Quantity * i.UnitPrice),
                Status = o.Status, CreatedAt = o.CreatedAt
            }).ToListAsync();

        return new DashboardDto
        {
            TodaySales = todayBills.Sum(b => b.TotalAmount),
            TodayOrders = await _context.Orders.CountAsync(o => o.CreatedAt.Date == today),
            TablesOccupied = tables.Count(t => t.Status == "Occupied"),
            TotalTables = tables.Count,
            PendingKots = pendingKots,
            RecentOrders = recentOrders
        };
    }
}
