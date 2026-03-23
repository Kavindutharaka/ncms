using NCMS.Core;
using Microsoft.EntityFrameworkCore;
using NCMS.Core.DTOs.Billing;
using NCMS.Core.Entities;
using NCMS.Infrastructure.Data;

namespace NCMS.Service;

public class BillingService
{
    private readonly AppDbContext _context;
    public BillingService(AppDbContext context) => _context = context;

    public async Task<BillDto?> GenerateBillAsync(GenerateBillRequest req, int userId)
    {
        var order = await _context.Orders.Include(o => o.Items).Include(o => o.Table)
            .FirstOrDefaultAsync(o => o.Id == req.OrderId);
        if (order == null || order.Status != "Open") return null;

        var existing = await _context.Bills.FirstOrDefaultAsync(b => b.OrderId == req.OrderId);
        if (existing != null) return await GetBillAsync(existing.Id);

        decimal subTotal = order.Items.Sum(i => i.Quantity * i.UnitPrice);
        decimal serviceCharge = order.Items
            .Where(i => i.HasServiceCharge)
            .Sum(i => i.Quantity * i.UnitPrice * i.ServiceChargePercent / 100m);
        decimal discountAmount = subTotal * req.DiscountPercent / 100m;

        var count = await _context.Bills.CountAsync() + 1;
        var bill = new Bill
        {
            BillNumber = $"BILL-{LkTime.Now:yyyyMMdd}-{count:D3}",
            OrderId = req.OrderId,
            SubTotal = subTotal,
            ServiceChargeTotal = serviceCharge,
            DiscountPercent = req.DiscountPercent,
            DiscountAmount = discountAmount,
            TotalAmount = subTotal + serviceCharge - discountAmount,
            Status = "Pending",
            GeneratedById = userId
        };
        _context.Bills.Add(bill);
        order.Status = "Billed";
        await _context.SaveChangesAsync();
        return await GetBillAsync(bill.Id);
    }

    public async Task<BillDto?> GetBillAsync(int id)
    {
        return await _context.Bills
            .Include(b => b.Order).ThenInclude(o => o.Table)
            .Include(b => b.Payments)
            .Include(b => b.CreditCustomer)
            .Where(b => b.Id == id)
            .Select(b => new BillDto
            {
                Id = b.Id, BillNumber = b.BillNumber, OrderId = b.OrderId,
                OrderNumber = b.Order.OrderNumber, TableNumber = b.Order.Table.TableNumber,
                SubTotal = b.SubTotal, ServiceChargeTotal = b.ServiceChargeTotal,
                DiscountPercent = b.DiscountPercent, DiscountAmount = b.DiscountAmount,
                TotalAmount = b.TotalAmount, Status = b.Status, CreatedAt = b.CreatedAt,
                CreditCustomerId = b.CreditCustomerId,
                CreditCustomerName = b.CreditCustomer != null ? b.CreditCustomer.Name : null,
                PaidAmount = b.Payments.Sum(p => p.Amount),
                BalanceDue = b.TotalAmount - b.Payments.Sum(p => p.Amount),
                Payments = b.Payments.Select(p => new BillPaymentDto
                {
                    Id = p.Id, PaymentMethod = p.PaymentMethod, Amount = p.Amount,
                    Reference = p.Reference, PaidAt = p.PaidAt
                }).ToList()
            }).FirstOrDefaultAsync();
    }

    public async Task<BillDto?> GetBillByOrderAsync(int orderId)
    {
        var bill = await _context.Bills.FirstOrDefaultAsync(b => b.OrderId == orderId);
        return bill == null ? null : await GetBillAsync(bill.Id);
    }

    public async Task<BillDto?> AddPaymentAsync(int billId, AddPaymentRequest req, int userId)
    {
        var bill = await _context.Bills
            .Include(b => b.Payments)
            .Include(b => b.Order).ThenInclude(o => o.Table)
            .Include(b => b.Order).ThenInclude(o => o.Items)
            .FirstOrDefaultAsync(b => b.Id == billId);
        if (bill == null || bill.Status == "Paid" || bill.Status == "Voided") return null;

        _context.BillPayments.Add(new BillPayment
        {
            BillId = billId, PaymentMethod = req.PaymentMethod,
            Amount = req.Amount, Reference = req.Reference, ReceivedById = userId
        });

        if (req.PaymentMethod == "Credit" && req.CreditCustomerId.HasValue)
        {
            bill.CreditCustomerId = req.CreditCustomerId.Value;
            _context.CustomerCreditTransactions.Add(new CustomerCreditTransaction
            {
                CustomerId = req.CreditCustomerId.Value,
                BillId = billId,
                Type = "Credit",
                Amount = req.Amount,
                Notes = $"Bill {bill.BillNumber}",
                CreatedById = userId
            });
        }

        await _context.SaveChangesAsync();

        var totalPaid = await _context.BillPayments.Where(p => p.BillId == billId).SumAsync(p => p.Amount);
        if (totalPaid >= bill.TotalAmount)
        {
            bill.Status = "Paid";
            bill.Order.Status = "Paid";
            bill.Order.Table.Status = "Available";

            // Deduct stock for all items when bill is paid
            foreach (var item in bill.Order.Items.Where(i => i.ProductId.HasValue))
            {
                var stock = await _context.StockLevels.FirstOrDefaultAsync(s => s.ProductId == item.ProductId!.Value);
                if (stock != null)
                {
                    stock.CurrentStock -= item.Quantity;
                    stock.LastUpdated = LkTime.Now;
                }
            }
        }
        else { bill.Status = "PartiallyPaid"; }
        await _context.SaveChangesAsync();
        return await GetBillAsync(billId);
    }

    public async Task<BillDto?> ApplyDiscountAsync(int billId, decimal discountPercent)
    {
        var bill = await _context.Bills.FindAsync(billId);
        if (bill == null || bill.Status == "Paid") return null;
        bill.DiscountPercent = discountPercent;
        bill.DiscountAmount = bill.SubTotal * discountPercent / 100m;
        bill.TotalAmount = bill.SubTotal + bill.ServiceChargeTotal - bill.DiscountAmount;
        await _context.SaveChangesAsync();
        return await GetBillAsync(billId);
    }
}