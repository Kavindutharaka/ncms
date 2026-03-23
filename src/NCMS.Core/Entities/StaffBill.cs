using System.ComponentModel.DataAnnotations.Schema;

namespace NCMS.Core.Entities;

public class StaffBill
{
    public int Id { get; set; }
    public string BillNumber { get; set; } = string.Empty;
    public string StaffName { get; set; } = string.Empty;
    public string Status { get; set; } = "Open"; // Open, Paid
    public DateTime CreatedAt { get; set; } = LkTime.Now;
    public ICollection<StaffBillItem> Items { get; set; } = new List<StaffBillItem>();
    public ICollection<StaffBillPayment> Payments { get; set; } = new List<StaffBillPayment>();
}

public class StaffBillItem
{
    public int Id { get; set; }
    public int StaffBillId { get; set; }
    public StaffBill StaffBill { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public string? Notes { get; set; }
    [NotMapped] public decimal LineTotal => Quantity * UnitPrice;
    [NotMapped] public decimal DiscountAmount => Math.Round(LineTotal * DiscountPercent / 100, 2);
    [NotMapped] public decimal FinalAmount => LineTotal - DiscountAmount;
}

public class StaffBillPayment
{
    public int Id { get; set; }
    public int StaffBillId { get; set; }
    public StaffBill StaffBill { get; set; } = null!;
    public string PaymentMethod { get; set; } = "Cash";
    public decimal Amount { get; set; }
    public string? Reference { get; set; }
    public DateTime PaidAt { get; set; } = LkTime.Now;
}
