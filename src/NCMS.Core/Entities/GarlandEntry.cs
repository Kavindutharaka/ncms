namespace NCMS.Core.Entities;

public class GarlandCommissionPayment
{
    public int Id { get; set; }
    public int GirlId { get; set; }
    public decimal Amount { get; set; }
    public string? Notes { get; set; }
    public int PaidById { get; set; }
    public DateTime PaidAt { get; set; } = LkTime.Now;

    public Girl Girl { get; set; } = null!;
    public User PaidBy { get; set; } = null!;
}

public class GarlandEntry
{
    public int Id { get; set; }
    public int GirlId { get; set; }
    public string GirlName { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public decimal TotalValue { get; set; }       // Quantity × UnitPrice
    public decimal CommissionPercent { get; set; } = 50; // default 50%
    public decimal CommissionEarned { get; set; }  // TotalValue × CommissionPercent / 100
    public int CreatedById { get; set; }
    public DateTime CreatedAt { get; set; } = LkTime.Now;

    public Girl Girl { get; set; } = null!;
    public Product Product { get; set; } = null!;
    public User CreatedBy { get; set; } = null!;
}
