using Microsoft.EntityFrameworkCore;
using NCMS.Core.DTOs.Tables;
using NCMS.Core.Entities;
using NCMS.Infrastructure.Data;

namespace NCMS.Service;

public class SupplierService
{
    private readonly AppDbContext _context;
    public SupplierService(AppDbContext context) => _context = context;

    public async Task<List<SupplierDto>> GetSuppliersAsync(bool activeOnly = false)
    {
        var query = _context.Suppliers.AsQueryable();
        if (activeOnly) query = query.Where(s => s.IsActive);
        return await query.OrderBy(s => s.Name)
            .Select(s => new SupplierDto
            {
                Id = s.Id, Name = s.Name, ContactPerson = s.ContactPerson,
                Phone = s.Phone, Email = s.Email, Address = s.Address, IsActive = s.IsActive
            }).ToListAsync();
    }

    public async Task<SupplierDto?> GetSupplierAsync(int id)
    {
        return await _context.Suppliers.Where(s => s.Id == id)
            .Select(s => new SupplierDto
            {
                Id = s.Id, Name = s.Name, ContactPerson = s.ContactPerson,
                Phone = s.Phone, Email = s.Email, Address = s.Address, IsActive = s.IsActive
            }).FirstOrDefaultAsync();
    }

    public async Task<SupplierDto> CreateSupplierAsync(CreateSupplierRequest req)
    {
        var entity = new Supplier
        {
            Name = req.Name, ContactPerson = req.ContactPerson,
            Phone = req.Phone, Email = req.Email, Address = req.Address
        };
        _context.Suppliers.Add(entity);
        await _context.SaveChangesAsync();
        return (await GetSupplierAsync(entity.Id))!;
    }

    public async Task<SupplierDto?> UpdateSupplierAsync(int id, CreateSupplierRequest req)
    {
        var entity = await _context.Suppliers.FindAsync(id);
        if (entity == null) return null;
        entity.Name = req.Name; entity.ContactPerson = req.ContactPerson;
        entity.Phone = req.Phone; entity.Email = req.Email; entity.Address = req.Address;
        await _context.SaveChangesAsync();
        return await GetSupplierAsync(id);
    }

    public async Task<bool> DeleteSupplierAsync(int id)
    {
        var entity = await _context.Suppliers.FindAsync(id);
        if (entity == null) return false;
        entity.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }
}
