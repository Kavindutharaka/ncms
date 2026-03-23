using Microsoft.EntityFrameworkCore;
using NCMS.Core.Entities;

namespace NCMS.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<GoodsReceivedNote> GoodsReceivedNotes => Set<GoodsReceivedNote>();
    public DbSet<GrnItem> GrnItems => Set<GrnItem>();
    public DbSet<StockLevel> StockLevels => Set<StockLevel>();
    public DbSet<RestaurantTable> RestaurantTables => Set<RestaurantTable>();
    public DbSet<TableReservation> TableReservations => Set<TableReservation>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<KotTicket> KotTickets => Set<KotTicket>();
    public DbSet<KotItem> KotItems => Set<KotItem>();
    public DbSet<Bill> Bills => Set<Bill>();
    public DbSet<BillPayment> BillPayments => Set<BillPayment>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CustomerCreditTransaction> CustomerCreditTransactions => Set<CustomerCreditTransaction>();
    public DbSet<RestaurantSettings> RestaurantSettings => Set<RestaurantSettings>();
    public DbSet<StaffBill> StaffBills => Set<StaffBill>();
    public DbSet<StaffBillItem> StaffBillItems => Set<StaffBillItem>();
    public DbSet<StaffBillPayment> StaffBillPayments => Set<StaffBillPayment>();
    public DbSet<Girl> Girls => Set<Girl>();
    public DbSet<GirlBill> GirlBills => Set<GirlBill>();
    public DbSet<GirlBillGirl> GirlBillGirls => Set<GirlBillGirl>();
    public DbSet<GirlBillItem> GirlBillItems => Set<GirlBillItem>();
    public DbSet<GirlBillPayment> GirlBillPayments => Set<GirlBillPayment>();
    public DbSet<GirlCommissionPayment> GirlCommissionPayments => Set<GirlCommissionPayment>();
    public DbSet<QuickBill> QuickBills => Set<QuickBill>();
    public DbSet<QuickBillItem> QuickBillItems => Set<QuickBillItem>();
    public DbSet<QuickBillPayment> QuickBillPayments => Set<QuickBillPayment>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<TableItemLog> TableItemLogs => Set<TableItemLog>();
    public DbSet<GarlandEntry> GarlandEntries => Set<GarlandEntry>();
    public DbSet<GarlandCommissionPayment> GarlandCommissionPayments => Set<GarlandCommissionPayment>();
    public DbSet<Package> Packages => Set<Package>();
    public DbSet<PackageItem> PackageItems => Set<PackageItem>();
    public DbSet<StockLoan> StockLoans => Set<StockLoan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e => { e.HasIndex(u => u.Username).IsUnique(); e.Property(u => u.Username).HasMaxLength(50); e.Property(u => u.PasswordHash).HasMaxLength(256); e.Property(u => u.FullName).HasMaxLength(100); e.Property(u => u.Role).HasMaxLength(20); });
        modelBuilder.Entity<ProductCategory>(e => { e.HasIndex(c => c.Name).IsUnique(); e.Property(c => c.Name).HasMaxLength(100); e.Property(c => c.Description).HasMaxLength(256); });
        modelBuilder.Entity<Product>(e => { e.Property(p => p.Name).HasMaxLength(150); e.Property(p => p.Price).HasPrecision(18, 2); e.Property(p => p.ServiceChargePercent).HasPrecision(5, 2); e.Property(p => p.ImageUrl).HasMaxLength(256); e.HasOne(p => p.Category).WithMany(c => c.Products).HasForeignKey(p => p.CategoryId); });
        modelBuilder.Entity<Supplier>(e => { e.Property(s => s.Name).HasMaxLength(150); e.Property(s => s.ContactPerson).HasMaxLength(100); e.Property(s => s.Phone).HasMaxLength(20); e.Property(s => s.Email).HasMaxLength(100); e.Property(s => s.Address).HasMaxLength(256); });
        modelBuilder.Entity<GoodsReceivedNote>(e => { e.HasIndex(g => g.GrnNumber).IsUnique(); e.Property(g => g.GrnNumber).HasMaxLength(20); e.Property(g => g.TotalCost).HasPrecision(18, 2); e.Property(g => g.Notes).HasMaxLength(500); e.HasOne(g => g.Supplier).WithMany().HasForeignKey(g => g.SupplierId); e.HasOne(g => g.ReceivedBy).WithMany().HasForeignKey(g => g.ReceivedById).OnDelete(DeleteBehavior.NoAction); });
        modelBuilder.Entity<GrnItem>(e => { e.Property(i => i.Quantity).HasPrecision(18, 3); e.Property(i => i.UnitCost).HasPrecision(18, 2); e.Property(i => i.TotalCost).HasPrecision(18, 2); e.HasOne(i => i.Grn).WithMany(g => g.Items).HasForeignKey(i => i.GrnId); e.HasOne(i => i.Product).WithMany().HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.NoAction); });
        modelBuilder.Entity<StockLevel>(e => { e.HasIndex(s => s.ProductId).IsUnique(); e.Property(s => s.CurrentStock).HasPrecision(18, 3); e.Property(s => s.MinimumStock).HasPrecision(18, 3); e.HasOne(s => s.Product).WithOne(p => p.StockLevel).HasForeignKey<StockLevel>(s => s.ProductId); });
        modelBuilder.Entity<RestaurantTable>(e => { e.HasIndex(t => t.TableNumber).IsUnique(); e.Property(t => t.TableNumber).HasMaxLength(10); e.Property(t => t.Status).HasMaxLength(20); });
        modelBuilder.Entity<TableReservation>(e => { e.Property(r => r.CustomerName).HasMaxLength(100); e.Property(r => r.CustomerPhone).HasMaxLength(20); e.Property(r => r.Status).HasMaxLength(20); e.Property(r => r.Notes).HasMaxLength(256); e.HasOne(r => r.Table).WithMany(t => t.Reservations).HasForeignKey(r => r.TableId); });
        modelBuilder.Entity<Order>(e => { e.HasIndex(o => o.OrderNumber).IsUnique(); e.Property(o => o.OrderNumber).HasMaxLength(20); e.Property(o => o.Status).HasMaxLength(20); e.HasOne(o => o.Table).WithMany(t => t.Orders).HasForeignKey(o => o.TableId); e.HasOne(o => o.Waiter).WithMany().HasForeignKey(o => o.WaiterId).OnDelete(DeleteBehavior.NoAction); });
        modelBuilder.Entity<OrderItem>(e => { e.Property(i => i.ProductName).HasMaxLength(150); e.Property(i => i.Quantity).HasPrecision(18, 3); e.Property(i => i.UnitPrice).HasPrecision(18, 2); e.Property(i => i.ServiceChargePercent).HasPrecision(5, 2); e.Property(i => i.KotStatus).HasMaxLength(20); e.Property(i => i.Notes).HasMaxLength(200); e.HasOne(i => i.Order).WithMany(o => o.Items).HasForeignKey(i => i.OrderId); e.HasOne(i => i.Product).WithMany().HasForeignKey(i => i.ProductId).IsRequired(false).OnDelete(DeleteBehavior.NoAction); });
        modelBuilder.Entity<KotTicket>(e => { e.HasIndex(k => k.KotNumber).IsUnique(); e.Property(k => k.KotNumber).HasMaxLength(20); e.Property(k => k.Status).HasMaxLength(20); e.HasOne(k => k.Order).WithMany(o => o.KotTickets).HasForeignKey(k => k.OrderId); });
        modelBuilder.Entity<KotItem>(e => { e.Property(i => i.Quantity).HasPrecision(18, 3); e.HasOne(i => i.Kot).WithMany(k => k.Items).HasForeignKey(i => i.KotId); e.HasOne(i => i.OrderItem).WithMany().HasForeignKey(i => i.OrderItemId).OnDelete(DeleteBehavior.NoAction); });
        modelBuilder.Entity<Bill>(e => { e.HasIndex(b => b.BillNumber).IsUnique(); e.Property(b => b.BillNumber).HasMaxLength(20); e.Property(b => b.SubTotal).HasPrecision(18, 2); e.Property(b => b.ServiceChargeTotal).HasPrecision(18, 2); e.Property(b => b.DiscountPercent).HasPrecision(5, 2); e.Property(b => b.DiscountAmount).HasPrecision(18, 2); e.Property(b => b.TotalAmount).HasPrecision(18, 2); e.Property(b => b.Status).HasMaxLength(20); e.HasOne(b => b.Order).WithOne(o => o.Bill).HasForeignKey<Bill>(b => b.OrderId); e.HasOne(b => b.GeneratedBy).WithMany().HasForeignKey(b => b.GeneratedById).OnDelete(DeleteBehavior.NoAction); e.HasOne(b => b.CreditCustomer).WithMany().HasForeignKey(b => b.CreditCustomerId).IsRequired(false).OnDelete(DeleteBehavior.NoAction); });
        modelBuilder.Entity<BillPayment>(e => { e.Property(p => p.PaymentMethod).HasMaxLength(20); e.Property(p => p.Amount).HasPrecision(18, 2); e.Property(p => p.Reference).HasMaxLength(100); e.HasOne(p => p.Bill).WithMany(b => b.Payments).HasForeignKey(p => p.BillId); e.HasOne(p => p.ReceivedBy).WithMany().HasForeignKey(p => p.ReceivedById).OnDelete(DeleteBehavior.NoAction); });
        modelBuilder.Entity<Customer>(e => { e.Property(c => c.Name).HasMaxLength(150); e.Property(c => c.Phone).HasMaxLength(20); e.Property(c => c.Email).HasMaxLength(100); });
        modelBuilder.Entity<CustomerCreditTransaction>(e => { e.Property(t => t.Type).HasMaxLength(20); e.Property(t => t.Amount).HasPrecision(18, 2); e.Property(t => t.Notes).HasMaxLength(256); e.HasOne(t => t.Customer).WithMany(c => c.CreditTransactions).HasForeignKey(t => t.CustomerId); e.HasOne(t => t.Bill).WithMany().HasForeignKey(t => t.BillId).IsRequired(false).OnDelete(DeleteBehavior.NoAction); e.HasOne(t => t.CreatedBy).WithMany().HasForeignKey(t => t.CreatedById).OnDelete(DeleteBehavior.NoAction); });
        modelBuilder.Entity<RestaurantSettings>(e => { e.Property(s => s.RestaurantName).HasMaxLength(150); e.Property(s => s.Address).HasMaxLength(300); e.Property(s => s.ContactNumber).HasMaxLength(30); });
        modelBuilder.Entity<StaffBill>(e => { e.HasIndex(b => b.BillNumber).IsUnique(); e.Property(b => b.BillNumber).HasMaxLength(20); e.Property(b => b.StaffName).HasMaxLength(100); e.Property(b => b.Status).HasMaxLength(20); });
        modelBuilder.Entity<StaffBillItem>(e => { e.Property(i => i.ProductName).HasMaxLength(150); e.Property(i => i.Quantity).HasPrecision(18, 3); e.Property(i => i.UnitPrice).HasPrecision(18, 2); e.Property(i => i.DiscountPercent).HasPrecision(5, 2); e.Property(i => i.Notes).HasMaxLength(200); e.HasOne(i => i.StaffBill).WithMany(b => b.Items).HasForeignKey(i => i.StaffBillId); e.HasOne(i => i.Product).WithMany().HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.NoAction); });
        modelBuilder.Entity<StaffBillPayment>(e => { e.Property(p => p.PaymentMethod).HasMaxLength(20); e.Property(p => p.Amount).HasPrecision(18, 2); e.Property(p => p.Reference).HasMaxLength(100); e.HasOne(p => p.StaffBill).WithMany(b => b.Payments).HasForeignKey(p => p.StaffBillId); });
        modelBuilder.Entity<Girl>(e => { e.Property(g => g.Name).HasMaxLength(100); e.Property(g => g.ContactNumber).HasMaxLength(30); e.Property(g => g.CommissionPercent).HasPrecision(5, 2); });
        modelBuilder.Entity<GirlBill>(e => { e.HasIndex(b => b.BillNumber).IsUnique(); e.Property(b => b.BillNumber).HasMaxLength(20); e.Property(b => b.Status).HasMaxLength(20); });
        modelBuilder.Entity<GirlBillGirl>(e => { e.HasOne(g => g.GirlBill).WithMany(b => b.Girls).HasForeignKey(g => g.GirlBillId); e.HasOne(g => g.Girl).WithMany(g => g.GirlBills).HasForeignKey(g => g.GirlId).OnDelete(DeleteBehavior.NoAction); });
        modelBuilder.Entity<GirlBillItem>(e => { e.Property(i => i.ProductName).HasMaxLength(150); e.Property(i => i.Quantity).HasPrecision(18, 3); e.Property(i => i.UnitPrice).HasPrecision(18, 2); e.Property(i => i.DiscountPercent).HasPrecision(5, 2); e.Property(i => i.ServiceChargePercent).HasPrecision(5, 2); e.Property(i => i.Notes).HasMaxLength(200); e.HasOne(i => i.GirlBill).WithMany(b => b.Items).HasForeignKey(i => i.GirlBillId); e.HasOne(i => i.Product).WithMany().HasForeignKey(i => i.ProductId).IsRequired(false).OnDelete(DeleteBehavior.NoAction); });
        modelBuilder.Entity<GirlBillPayment>(e => { e.Property(p => p.PaymentMethod).HasMaxLength(20); e.Property(p => p.Amount).HasPrecision(18, 2); e.Property(p => p.Reference).HasMaxLength(100); e.HasOne(p => p.GirlBill).WithMany(b => b.Payments).HasForeignKey(p => p.GirlBillId); });
        modelBuilder.Entity<GirlCommissionPayment>(e => { e.Property(p => p.Amount).HasPrecision(18, 2); e.Property(p => p.Notes).HasMaxLength(256); e.HasOne(p => p.Girl).WithMany(g => g.CommissionPayments).HasForeignKey(p => p.GirlId); });
        modelBuilder.Entity<QuickBill>(e => { e.HasIndex(b => b.BillNumber).IsUnique(); e.Property(b => b.BillNumber).HasMaxLength(20); e.Property(b => b.Notes).HasMaxLength(256); e.Property(b => b.Status).HasMaxLength(20); e.Property(b => b.ServiceChargeAmount).HasPrecision(18, 2); });
        modelBuilder.Entity<QuickBillItem>(e => { e.Property(i => i.ProductName).HasMaxLength(150); e.Property(i => i.Quantity).HasPrecision(18, 3); e.Property(i => i.UnitPrice).HasPrecision(18, 2); e.Property(i => i.DiscountPercent).HasPrecision(5, 2); e.Property(i => i.Notes).HasMaxLength(200); e.HasOne(i => i.QuickBill).WithMany(b => b.Items).HasForeignKey(i => i.QuickBillId); e.HasOne(i => i.Product).WithMany().HasForeignKey(i => i.ProductId).IsRequired(false).OnDelete(DeleteBehavior.NoAction); });
        modelBuilder.Entity<Package>(e => { e.HasIndex(p => p.Name).IsUnique(); e.Property(p => p.Name).HasMaxLength(150); e.Property(p => p.Price).HasPrecision(18, 2); });
        modelBuilder.Entity<PackageItem>(e => { e.Property(i => i.Quantity).HasPrecision(18, 3); e.HasOne(i => i.Package).WithMany(p => p.Items).HasForeignKey(i => i.PackageId); e.HasOne(i => i.Product).WithMany().HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.NoAction); });
        modelBuilder.Entity<StockLoan>(e => { e.Property(l => l.ProductName).HasMaxLength(150); e.Property(l => l.Quantity).HasPrecision(18, 3); e.Property(l => l.PersonName).HasMaxLength(100); e.Property(l => l.Notes).HasMaxLength(256); e.Property(l => l.Status).HasMaxLength(20); e.HasOne(l => l.Product).WithMany().HasForeignKey(l => l.ProductId).OnDelete(DeleteBehavior.NoAction); e.HasIndex(l => l.OutAt); });
        modelBuilder.Entity<QuickBillPayment>(e => { e.Property(p => p.PaymentMethod).HasMaxLength(20); e.Property(p => p.Amount).HasPrecision(18, 2); e.Property(p => p.Reference).HasMaxLength(100); e.HasOne(p => p.QuickBill).WithMany(b => b.Payments).HasForeignKey(p => p.QuickBillId); });
        modelBuilder.Entity<Session>(e => { e.HasIndex(s => s.SessionNumber).IsUnique(); e.Property(s => s.SessionNumber).HasMaxLength(20); e.Property(s => s.Status).HasMaxLength(20); e.HasOne(s => s.StartedBy).WithMany().HasForeignKey(s => s.StartedById).OnDelete(DeleteBehavior.NoAction); });
        modelBuilder.Entity<TableItemLog>(e => { e.Property(l => l.TableNumber).HasMaxLength(20); e.Property(l => l.ProductName).HasMaxLength(150); e.Property(l => l.WaiterName).HasMaxLength(100); e.Property(l => l.Quantity).HasPrecision(18, 3); e.HasIndex(l => l.LoggedAt); });
        modelBuilder.Entity<GarlandEntry>(e => {
            e.Property(g => g.GirlName).HasMaxLength(100);
            e.Property(g => g.ProductName).HasMaxLength(150);
            e.Property(g => g.Quantity).HasPrecision(18, 3);
            e.Property(g => g.UnitPrice).HasPrecision(18, 2);
            e.Property(g => g.TotalValue).HasPrecision(18, 2);
            e.Property(g => g.CommissionPercent).HasPrecision(5, 2);
            e.Property(g => g.CommissionEarned).HasPrecision(18, 2);
            e.HasIndex(g => g.CreatedAt);
            e.HasOne(g => g.Girl).WithMany().HasForeignKey(g => g.GirlId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne(g => g.Product).WithMany().HasForeignKey(g => g.ProductId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne(g => g.CreatedBy).WithMany().HasForeignKey(g => g.CreatedById).OnDelete(DeleteBehavior.NoAction);
        });
        modelBuilder.Entity<GarlandCommissionPayment>(e => {
            e.Property(p => p.Amount).HasPrecision(18, 2);
            e.Property(p => p.Notes).HasMaxLength(256);
            e.HasOne(p => p.Girl).WithMany().HasForeignKey(p => p.GirlId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne(p => p.PaidBy).WithMany().HasForeignKey(p => p.PaidById).OnDelete(DeleteBehavior.NoAction);
        });
    }
}
