namespace NCMS.Core.Entities;

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int? ProductId { get; set; }
    public bool IsPackageHeader { get; set; } = false;
    public int? PackageId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public bool HasServiceCharge { get; set; }
    public decimal ServiceChargePercent { get; set; }
    public string KotStatus { get; set; } = "Pending"; // Pending, Preparing, Ready, Served, N/A
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = LkTime.Now;

    public Order Order { get; set; } = null!;
    public Product? Product { get; set; }
}
