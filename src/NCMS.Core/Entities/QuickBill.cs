using System.ComponentModel.DataAnnotations.Schema;

namespace NCMS.Core.Entities;

public class QuickBill
{
    public int Id { get; set; }
    public string BillNumber { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public decimal ServiceChargeAmount { get; set; } = 0; // manual flat SC added by user
    public string Status { get; set; } = "Open"; // Open, Paid
    public DateTime CreatedAt { get; set; } = LkTime.Now;

    public ICollection<QuickBillItem> Items { get; set; } = new List<QuickBillItem>();
    public ICollection<QuickBillPayment> Payments { get; set; } = new List<QuickBillPayment>();

    [NotMapped] public decimal SubTotal => Items.Sum(i => i.FinalAmount);
    [NotMapped] public decimal TotalDiscount => Items.Sum(i => i.DiscountAmount);
    [NotMapped] public decimal Total => SubTotal + ServiceChargeAmount;
    [NotMapped] public decimal PaidAmount => Payments.Sum(p => p.Amount);
    [NotMapped] public decimal BalanceDue => Math.Max(0, Total - PaidAmount);
}

public class QuickBillItem
{
    public int Id { get; set; }
    public int QuickBillId { get; set; }
    public int? ProductId { get; set; }          // null for package header lines
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public decimal DiscountPercent { get; set; } = 0;
    public string? Notes { get; set; }
    public bool IsPackageHeader { get; set; } = false;
    public int? PackageId { get; set; }          // groups items from same package

    public QuickBill QuickBill { get; set; } = null!;
    public Product? Product { get; set; }

    [NotMapped] public decimal LineTotal => Quantity * UnitPrice;
    [NotMapped] public decimal DiscountAmount => LineTotal * DiscountPercent / 100m;
    [NotMapped] public decimal FinalAmount => LineTotal - DiscountAmount;
}

public class QuickBillPayment
{
    public int Id { get; set; }
    public int QuickBillId { get; set; }
    public string PaymentMethod { get; set; } = "Cash";
    public decimal Amount { get; set; }
    public string? Reference { get; set; }
    public DateTime PaidAt { get; set; } = LkTime.Now;

    public QuickBill QuickBill { get; set; } = null!;
}
