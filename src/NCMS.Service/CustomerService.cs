using Microsoft.EntityFrameworkCore;
using NCMS.Core.DTOs.Customers;
using NCMS.Core.Entities;
using NCMS.Infrastructure.Data;

namespace NCMS.Service;

public class CustomerService
{
    private readonly AppDbContext _context;
    public CustomerService(AppDbContext context) => _context = context;

    public async Task<List<CustomerDto>> GetAllAsync()
    {
        return await _context.Customers
            .Where(c => c.IsActive)
            .Select(c => new CustomerDto
            {
                Id = c.Id, Name = c.Name, Phone = c.Phone, Email = c.Email, IsActive = c.IsActive,
                TotalCredit = c.CreditTransactions.Where(t => t.Type == "Credit").Sum(t => t.Amount),
                TotalSettled = c.CreditTransactions.Where(t => t.Type == "Settlement").Sum(t => t.Amount),
                Balance = c.CreditTransactions.Where(t => t.Type == "Credit").Sum(t => t.Amount)
                         - c.CreditTransactions.Where(t => t.Type == "Settlement").Sum(t => t.Amount)
            })
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<CustomerDto?> GetAsync(int id)
    {
        return await _context.Customers
            .Where(c => c.Id == id)
            .Select(c => new CustomerDto
            {
                Id = c.Id, Name = c.Name, Phone = c.Phone, Email = c.Email, IsActive = c.IsActive,
                TotalCredit = c.CreditTransactions.Where(t => t.Type == "Credit").Sum(t => t.Amount),
                TotalSettled = c.CreditTransactions.Where(t => t.Type == "Settlement").Sum(t => t.Amount),
                Balance = c.CreditTransactions.Where(t => t.Type == "Credit").Sum(t => t.Amount)
                         - c.CreditTransactions.Where(t => t.Type == "Settlement").Sum(t => t.Amount)
            })
            .FirstOrDefaultAsync();
    }

    public async Task<CustomerDto> CreateAsync(CreateCustomerRequest req)
    {
        var customer = new Customer { Name = req.Name, Phone = req.Phone, Email = req.Email };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        return (await GetAsync(customer.Id))!;
    }

    public async Task<CustomerBalanceSheetDto?> GetBalanceSheetAsync(int id)
    {
        var customer = await GetAsync(id);
        if (customer == null) return null;
        var transactions = await _context.CustomerCreditTransactions
            .Include(t => t.Bill)
            .Include(t => t.CreatedBy)
            .Where(t => t.CustomerId == id)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new CustomerCreditTransactionDto
            {
                Id = t.Id, Type = t.Type, Amount = t.Amount, Notes = t.Notes,
                BillNumber = t.Bill != null ? t.Bill.BillNumber : null,
                CreatedAt = t.CreatedAt, CreatedBy = t.CreatedBy.FullName
            })
            .ToListAsync();
        return new CustomerBalanceSheetDto { Customer = customer, Transactions = transactions };
    }

    public async Task<CustomerBalanceSheetDto?> SettleCreditAsync(SettleCreditRequest req, int userId)
    {
        var customer = await _context.Customers.FindAsync(req.CustomerId);
        if (customer == null) return null;
        _context.CustomerCreditTransactions.Add(new CustomerCreditTransaction
        {
            CustomerId = req.CustomerId, Type = "Settlement",
            Amount = req.Amount, Notes = req.Notes, CreatedById = userId
        });
        await _context.SaveChangesAsync();
        return await GetBalanceSheetAsync(req.CustomerId);
    }
}